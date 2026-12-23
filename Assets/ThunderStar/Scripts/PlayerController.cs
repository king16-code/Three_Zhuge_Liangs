using UnityEngine;
using UnityEngine.InputSystem;

namespace ThunderStar
{
    /// <summary>The player's blue interceptor. Keyboard/mouse movement, automatic fire, shield aura.</summary>
    public class PlayerController : MonoBehaviour
    {
        public const float HitRadius = 0.21f;
        private const float MoveSpeed = 8.2f;
        private const float FireInterval = 0.11f;

        private GameManager manager;
        private Transform visual;
        private SpriteRenderer bodyRenderer;
        private SpriteRenderer glowRenderer;
        private SpriteRenderer shieldRenderer;
        private SpriteRenderer flameRenderer;
        private Sprite[] flames;
        private float fireTimer;
        private float trailTimer;
        private float roll;

        public Vector2 Position { get { return transform.position; } }

        public void Init(GameManager game)
        {
            manager = game;
            GameObject visualGo = new GameObject("Fighter Visual");
            visualGo.transform.SetParent(transform, false);
            visualGo.transform.localScale = Vector3.one * 1.25f;
            visual = visualGo.transform;
            bodyRenderer = visualGo.AddComponent<SpriteRenderer>();
            bodyRenderer.sprite = Resources.Load<Sprite>("Sprites/Player_Fighter");
            bodyRenderer.sortingOrder = 20;

            GameObject glowGo = new GameObject("Fighter Halo");
            glowGo.transform.SetParent(transform, false);
            glowGo.transform.localPosition = new Vector3(0f, 0f, 0f);
            glowGo.transform.localScale = Vector3.one * 1.72f;
            glowRenderer = glowGo.AddComponent<SpriteRenderer>();
            glowRenderer.sprite = ProceduralArt.Glow;
            glowRenderer.color = new Color(0.22f, 0.62f, 1f, 0.30f);
            glowRenderer.sortingOrder = 19;

            flames = new Sprite[20];
            for (int i = 0; i < flames.Length; i++)
            {
                flames[i] = Resources.Load<Sprite>("Sprites/Flame_" + i.ToString("00"));
            }
            GameObject flameGo = new GameObject("Engine Flame");
            flameGo.transform.SetParent(visual, false);
            flameGo.transform.localPosition = new Vector3(0f, -0.36f, 0f);
            flameGo.transform.localScale = new Vector3(1.15f, 1.12f, 1f);
            flameRenderer = flameGo.AddComponent<SpriteRenderer>();
            flameRenderer.sprite = flames[0];
            flameRenderer.color = new Color(1f, 0.78f, 0.46f, 0.91f);
            flameRenderer.sortingOrder = 19;

            GameObject shieldGo = new GameObject("Energy Shield");
            shieldGo.transform.SetParent(transform, false);
            shieldGo.transform.localScale = Vector3.one * 1.75f;
            shieldRenderer = shieldGo.AddComponent<SpriteRenderer>();
            shieldRenderer.sprite = Resources.Load<Sprite>("Sprites/Shield");
            shieldRenderer.color = new Color(0.32f, 0.88f, 1f, 0.48f);
            shieldRenderer.sortingOrder = 26;
            shieldRenderer.enabled = false;
        }

        public void ResetForGame(Vector3 position)
        {
            gameObject.SetActive(true);
            transform.position = position;
            transform.rotation = Quaternion.identity;
            if (visual != null) visual.localRotation = Quaternion.identity;
            roll = 0f;
            fireTimer = 0.06f;
            trailTimer = 0f;
            if (bodyRenderer != null) bodyRenderer.color = Color.white;
            if (shieldRenderer != null) shieldRenderer.enabled = false;
        }

        private void Update()
        {
            if (manager == null || manager.State != GameState.Playing) return;
            float dt = Time.deltaTime;
            if (dt <= 0f) return;

            Vector3 pos = transform.position;
            Vector2 input = Vector2.zero;
            Keyboard kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) input.x -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) input.x += 1f;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) input.y -= 1f;
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) input.y += 1f;
            }
            if (input.sqrMagnitude > 1f) input.Normalize();
            float horizontalVelocity = input.x * MoveSpeed;

            Mouse mouse = Mouse.current;
            if (mouse != null && mouse.leftButton.isPressed)
            {
                Vector2 screen = mouse.position.ReadValue();
                Vector3 target = manager.Cam.ScreenToWorldPoint(new Vector3(screen.x, screen.y, 10f));
                Vector3 next = Vector3.MoveTowards(pos, new Vector3(Mathf.Clamp(target.x, -6.62f, 6.62f), Mathf.Clamp(target.y, -5.20f, 4.82f), 0f), 12.5f * dt);
                horizontalVelocity = (next.x - pos.x) / dt;
                pos = new Vector3(next.x, next.y, 0f);
            }
            else
            {
                pos.x = Mathf.Clamp(pos.x + input.x * MoveSpeed * dt, -6.62f, 6.62f);
                pos.y = Mathf.Clamp(pos.y + input.y * MoveSpeed * dt, -5.20f, 4.82f);
            }
            pos.z = 0f;
            transform.position = pos;

            float targetRoll = Mathf.Clamp(-horizontalVelocity * 2.35f, -18f, 18f);
            roll = Mathf.Lerp(roll, targetRoll, Mathf.Clamp01(dt * 13f));
            if (visual != null) visual.localRotation = Quaternion.Euler(0f, 0f, roll);

            if (!manager.VictoryPending)
            {
                fireTimer -= dt;
                if (fireTimer <= 0f)
                {
                    fireTimer += FireInterval;
                    if (fireTimer < 0f) fireTimer = FireInterval;
                    FireVolley();
                }
            }
            UpdateVisuals(dt);
        }

        private void FireVolley()
        {
            int level = Mathf.Clamp(manager.WeaponLevel, 1, 5);
            float[] offsets;
            float[] angles;
            if (level == 1) { offsets = new[] { 0f }; angles = new[] { 0f }; }
            else if (level == 2) { offsets = new[] { -0.17f, 0.17f }; angles = new[] { 0f, 0f }; }
            else if (level == 3) { offsets = new[] { -0.22f, 0f, 0.22f }; angles = new[] { -9f, 0f, 9f }; }
            else if (level == 4) { offsets = new[] { -0.34f, -0.12f, 0.12f, 0.34f }; angles = new[] { -15f, -5f, 5f, 15f }; }
            else { offsets = new[] { -0.44f, -0.23f, 0f, 0.23f, 0.44f }; angles = new[] { -20f, -10f, 0f, 10f, 20f }; }

            for (int i = 0; i < offsets.Length; i++)
            {
                Vector2 origin = (Vector2)transform.position + new Vector2(offsets[i], 0.48f);
                Vector2 dir = (Vector2)(Quaternion.Euler(0f, 0f, angles[i]) * Vector3.up);
                manager.SpawnPlayerBullet(origin, dir);
            }
            manager.SpawnMuzzleFlash((Vector2)transform.position + new Vector2(0f, 0.55f));
            if (manager.Audio != null) manager.Audio.PlayLaser();
        }

        private void UpdateVisuals(float dt)
        {
            if (flames != null && flameRenderer != null && flames.Length > 0)
            {
                int frame = Mathf.FloorToInt(Time.time * 42f) % flames.Length;
                if (flames[frame] != null) flameRenderer.sprite = flames[frame];
            }
            if (glowRenderer != null)
            {
                float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 10f);
                glowRenderer.color = new Color(0.22f, 0.62f, 1f, 0.24f + 0.12f * pulse);
                glowRenderer.transform.localScale = Vector3.one * (1.66f + 0.09f * pulse);
            }
            if (bodyRenderer != null)
            {
                if (manager.InvulnerableTimer > 0f)
                {
                    float a = Mathf.Sin(Time.unscaledTime * 27f) > 0f ? 0.36f : 1f;
                    bodyRenderer.color = new Color(1f, 1f, 1f, a);
                }
                else bodyRenderer.color = Color.white;
            }
            if (shieldRenderer != null)
            {
                bool show = manager.ShieldCharges > 0 && !manager.VictoryPending;
                shieldRenderer.enabled = show;
                if (show)
                {
                    float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 7f);
                    shieldRenderer.color = new Color(0.32f, 0.88f, 1f, 0.30f + 0.30f * pulse);
                    shieldRenderer.transform.localScale = Vector3.one * (1.70f + 0.12f * pulse);
                }
            }
            trailTimer -= dt;
            if (trailTimer <= 0f)
            {
                trailTimer = 0.055f;
                Vector3 p = transform.position;
                manager.SpawnEngineTrail(new Vector3(p.x + Random.Range(-0.09f, 0.09f), p.y - 0.50f, 0f));
            }
        }
    }
}
