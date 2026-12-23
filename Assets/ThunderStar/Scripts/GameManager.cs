using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ThunderStar
{
    /// <summary>
    /// THUNDER STAR — a Thunder Fighter inspired vertical shoot-'em-up.
    /// Owns the run state, score and overall flow. Gameplay, waves and HUD are in partial files.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public partial class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public GameState State { get; private set; }
        public PlayerController Player { get; private set; }
        public BossController Boss { get; private set; }
        public Camera Cam { get; private set; }
        public GameAudio Audio { get; private set; }
        public SpaceBackground Background { get; private set; }

        public int Score { get; private set; }
        public int HighScore { get; private set; }
        public int Lives { get; private set; }
        public int WeaponLevel { get; private set; }
        public int ShieldCharges { get; private set; }
        public int Combo { get; private set; }
        public int MaxCombo { get; private set; }
        public int WaveIndex { get; private set; }
        public float InvulnerableTimer { get; private set; }
        public float ComboTimer { get; private set; }
        public float StageTime { get; private set; }
        public bool VictoryPending { get; private set; }
        public bool BossSpawned { get; private set; }
        public bool IsPlaying { get { return State == GameState.Playing; } }
        public bool BossActive { get { return Boss != null && !Boss.Defeated; } }

        private Transform runtimeRoot;
        private Transform fxRoot;
        private readonly List<Enemy> enemies = new List<Enemy>();
        private readonly List<Projectile> playerShots = new List<Projectile>();
        private readonly List<Projectile> enemyShots = new List<Projectile>();
        private readonly List<Pickup> pickups = new List<Pickup>();
        private Coroutine stageRoutine;
        private Coroutine victoryRoutine;
        private int killsSinceDrop;
        private int pickupSequence;
        private int enemySerial;
        private float shakeTimer;
        private float shakeDuration;
        private float shakeMagnitude;
        private bool initialized;
        private bool prevConfirmHeld;
        private bool prevPauseHeld;
        private bool prevRestartHeld;
        private bool prevMuteHeld;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            Application.targetFrameRate = 120;
            Application.runInBackground = true;
            QualitySettings.vSyncCount = 1;
            HighScore = PlayerPrefs.GetInt("ThunderStar.HighScore", 0);

            Cam = Camera.main;
            if (Cam == null) Cam = FindAnyObjectByType<Camera>();
            ConfigureCamera();

            State = GameState.Title;
            Time.timeScale = 1f;

            runtimeRoot = new GameObject("Runtime World").transform;
            runtimeRoot.SetParent(transform, false);
            fxRoot = new GameObject("VFX").transform;
            fxRoot.SetParent(transform, false);

            GameObject backgroundGo = new GameObject("Space Background");
            backgroundGo.transform.SetParent(transform, false);
            Background = backgroundGo.AddComponent<SpaceBackground>();
            Background.Init(this);

            Audio = gameObject.AddComponent<GameAudio>();
            Audio.Init(this);

            GameObject playerGo = new GameObject("Player Fighter");
            playerGo.transform.SetParent(runtimeRoot, false);
            Player = playerGo.AddComponent<PlayerController>();
            Player.Init(this);
            playerGo.SetActive(false);

            BuildUI();
            initialized = true;
            PopulateResult(false);
            UpdateHudNow();
            Audio.SetState(GameState.Title);
        }

        private void ConfigureCamera()
        {
            if (Cam == null) return;
            Cam.orthographic = true;
            Cam.orthographicSize = 6.2f;
            Cam.transform.position = new Vector3(0f, 0f, -10f);
            Cam.transform.rotation = Quaternion.identity;
            Cam.clearFlags = CameraClearFlags.SolidColor;
            Cam.backgroundColor = new Color(0.006f, 0.008f, 0.025f, 1f);
            Cam.nearClipPlane = 0.1f;
            Cam.farClipPlane = 100f;
            Cam.allowHDR = true;
        }

        private void Start()
        {
            // Begin on the title screen with the animated backdrop already running.
            Audio.SetState(GameState.Title);
        }

        private void Update()
        {
            if (!initialized) return;
            HandleGlobalInput();
            float unscaledDt = Time.unscaledDeltaTime;
            if (State == GameState.Playing)
            {
                float dt = Time.deltaTime;
                StageTime += dt;
                if (InvulnerableTimer > 0f) InvulnerableTimer = Mathf.Max(0f, InvulnerableTimer - dt);
                if (ComboTimer > 0f)
                {
                    ComboTimer -= dt;
                    if (ComboTimer <= 0f) Combo = 0;
                }
                CleanupLists();
                UpdateCollisions(dt);
            }
            UpdateCameraShake(unscaledDt);
            UpdateUI(unscaledDt);
        }

        private void HandleGlobalInput()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null) return;

            // Manual rising-edge detection is reliable for both real keyboards and queued automation input.
            bool confirmHeld = kb.spaceKey.isPressed || kb.enterKey.isPressed || kb.numpadEnterKey.isPressed;
            bool pauseHeld = kb.escapeKey.isPressed || kb.pKey.isPressed;
            bool restartHeld = kb.rKey.isPressed;
            bool muteHeld = kb.mKey.isPressed;
            bool confirmPressed = confirmHeld && !prevConfirmHeld;
            bool pausePressed = pauseHeld && !prevPauseHeld;
            bool restartPressed = restartHeld && !prevRestartHeld;
            bool mutePressed = muteHeld && !prevMuteHeld;
            prevConfirmHeld = confirmHeld;
            prevPauseHeld = pauseHeld;
            prevRestartHeld = restartHeld;
            prevMuteHeld = muteHeld;

            if (mutePressed && Audio != null)
            {
                bool muted = Audio.ToggleMute();
                ShowToast(muted ? "音频已静音  //  MUTE" : "音频已开启  //  AUDIO ON", 1.3f, Cyan);
            }

            if (State == GameState.Title)
            {
                if (confirmPressed) StartGame();
            }
            else if (State == GameState.Playing)
            {
                if (pausePressed) PauseGame();
                else if (restartPressed) StartGame();
            }
            else if (State == GameState.Paused)
            {
                if (pausePressed) ResumeGame();
                else if (restartPressed)
                {
                    Time.timeScale = 1f;
                    StartGame();
                }
            }
            else
            {
                if (confirmPressed || restartPressed) StartGame();
            }
        }

        public void StartGame()
        {
            if (stageRoutine != null) { StopCoroutine(stageRoutine); stageRoutine = null; }
            if (victoryRoutine != null) { StopCoroutine(victoryRoutine); victoryRoutine = null; }
            Time.timeScale = 1f;
            ClearRuntime();

            Score = 0;
            Lives = 3;
            WeaponLevel = 1;
            ShieldCharges = 0;
            Combo = 0;
            MaxCombo = 0;
            WaveIndex = 0;
            InvulnerableTimer = 1.25f;
            ComboTimer = 0f;
            StageTime = 0f;
            VictoryPending = false;
            BossSpawned = false;
            killsSinceDrop = 0;
            pickupSequence = 0;
            enemySerial = 0;
            shakeTimer = 0f;
            shakeMagnitude = 0f;
            if (Cam != null) Cam.transform.position = new Vector3(0f, 0f, -10f);

            Player.ResetForGame(new Vector3(0f, -4.65f, 0f));
            SetState(GameState.Playing);
            SetStageLabel("SECTOR 01 // OUTER RIM");
            ShowToast("THUNDER STAR  ·  星域出击", 2.2f, Gold);
            stageRoutine = StartCoroutine(StageRoutine());
            UpdateHudNow();
        }

        public void PauseGame()
        {
            if (State != GameState.Playing) return;
            Time.timeScale = 0f;
            SetState(GameState.Paused);
        }

        public void ResumeGame()
        {
            if (State != GameState.Paused) return;
            Time.timeScale = 1f;
            SetState(GameState.Playing);
        }

        private void SetState(GameState state)
        {
            State = state;
            if (Audio != null) Audio.SetState(state);
        }

        private void FinishRun(bool victory)
        {
            if (State == GameState.GameOver || State == GameState.Victory) return;
            if (!victory && stageRoutine != null)
            {
                StopCoroutine(stageRoutine);
                stageRoutine = null;
            }
            if (victory && stageRoutine != null)
            {
                StopCoroutine(stageRoutine);
                stageRoutine = null;
            }
            if (Score > HighScore)
            {
                HighScore = Score;
                PlayerPrefs.SetInt("ThunderStar.HighScore", HighScore);
                PlayerPrefs.Save();
            }
            Time.timeScale = 1f;
            PopulateResult(victory);
            SetState(victory ? GameState.Victory : GameState.GameOver);
        }

        private void ClearRuntime()
        {
            for (int i = 0; i < enemies.Count; i++) if (enemies[i] != null) Destroy(enemies[i].gameObject);
            for (int i = 0; i < playerShots.Count; i++) if (playerShots[i] != null) Destroy(playerShots[i].gameObject);
            for (int i = 0; i < enemyShots.Count; i++) if (enemyShots[i] != null) Destroy(enemyShots[i].gameObject);
            for (int i = 0; i < pickups.Count; i++) if (pickups[i] != null) Destroy(pickups[i].gameObject);
            enemies.Clear();
            playerShots.Clear();
            enemyShots.Clear();
            pickups.Clear();
            if (Boss != null) { Destroy(Boss.gameObject); Boss = null; }
            if (fxRoot != null)
            {
                for (int i = fxRoot.childCount - 1; i >= 0; i--) Destroy(fxRoot.GetChild(i).gameObject);
            }
        }

        private void CleanupLists()
        {
            for (int i = enemies.Count - 1; i >= 0; i--)
                if (enemies[i] == null || !enemies[i].alive) enemies.RemoveAt(i);
            for (int i = playerShots.Count - 1; i >= 0; i--)
                if (playerShots[i] == null || !playerShots[i].alive) playerShots.RemoveAt(i);
            for (int i = enemyShots.Count - 1; i >= 0; i--)
                if (enemyShots[i] == null || !enemyShots[i].alive) enemyShots.RemoveAt(i);
            for (int i = pickups.Count - 1; i >= 0; i--)
                if (pickups[i] == null || !pickups[i].alive) pickups.RemoveAt(i);
        }

        public void Shake(float magnitude, float duration)
        {
            if (duration <= 0f) return;
            if (magnitude >= shakeMagnitude || shakeTimer <= 0f)
            {
                shakeMagnitude = magnitude;
                shakeDuration = duration;
                shakeTimer = duration;
            }
        }

        private void UpdateCameraShake(float dt)
        {
            if (Cam == null) return;
            if (shakeTimer > 0f)
            {
                shakeTimer -= dt;
                if (shakeTimer <= 0f)
                {
                    shakeMagnitude = 0f;
                    Cam.transform.position = new Vector3(0f, 0f, -10f);
                }
                else
                {
                    float k = Mathf.Clamp01(shakeTimer / shakeDuration);
                    Vector2 offset = Random.insideUnitCircle * shakeMagnitude * k;
                    Cam.transform.position = new Vector3(offset.x, offset.y, -10f);
                }
            }
        }
    }
}
