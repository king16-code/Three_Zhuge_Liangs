using UnityEngine;

namespace ThunderStar
{
    /// <summary>Arcade enemy with lightweight, readable attack patterns for each ship class.</summary>
    public class Enemy : MonoBehaviour
    {
        public EnemyKind kind;
        public bool alive = true;
        public float radius = 0.4f;
        public int scoreValue = 150;
        public float dropChance = 0.05f;
        public int health;
        public int maxHealth;

        private GameManager manager;
        private SpriteRenderer sr;
        private Color baseColor = Color.white;
        private float age;
        private float startX;
        private float anchorY;
        private float phase;
        private float fireTimer;
        private float altTimer;
        private float flashTimer;

        public void Init(GameManager game, EnemyKind enemyKind, float spawnX, float spawnY, float targetY, int wave)
        {
            manager = game;
            kind = enemyKind;
            startX = spawnX;
            anchorY = targetY;
            transform.position = new Vector3(spawnX, spawnY, 0f);
            phase = Random.value * 6.2831853f;
            age = 0f;
            alive = true;
            fireTimer = 0.95f + Random.value * 0.7f;
            altTimer = 1.25f + Random.value * 0.6f;
            string spriteName;
            float scale;
            switch (kind)
            {
                case EnemyKind.Scout:
                    maxHealth = 24; radius = 0.35f; scoreValue = 150; dropChance = 0.055f; spriteName = "Enemy_Scout"; scale = 1.16f; break;
                case EnemyKind.Striker:
                    maxHealth = 52; radius = 0.43f; scoreValue = 300; dropChance = 0.10f; spriteName = "Enemy_Striker"; scale = 1.18f; break;
                case EnemyKind.Tank:
                    maxHealth = 145; radius = 0.58f; scoreValue = 800; dropChance = 0.34f; spriteName = "Enemy_Tank"; scale = 1.55f; baseColor = new Color(0.91f, 0.93f, 1f, 1f); break;
                default:
                    maxHealth = 245; radius = 0.54f; scoreValue = 1500; dropChance = 0.68f; spriteName = "Enemy_Elite"; scale = 1.38f; break;
            }
            float healthScale = 1f + Mathf.Min(0.28f, wave * 0.025f);
            maxHealth = Mathf.RoundToInt(maxHealth * healthScale);
            health = maxHealth;
            sr = gameObject.AddComponent<SpriteRenderer>();
            sr.sprite = Resources.Load<Sprite>("Sprites/" + spriteName);
            sr.color = baseColor;
            sr.sortingOrder = 10;
            transform.localScale = Vector3.one * scale;

            if (kind == EnemyKind.Elite || kind == EnemyKind.Tank)
            {
                GameObject halo = new GameObject("Threat Halo");
                halo.transform.SetParent(transform, false);
                halo.transform.localScale = Vector3.one * (kind == EnemyKind.Elite ? 2.3f : 2.6f);
                var hr = halo.AddComponent<SpriteRenderer>();
                hr.sprite = ProceduralArt.Glow;
                hr.color = kind == EnemyKind.Elite ? new Color(1f, 0.24f, 0.18f, 0.31f) : new Color(0.42f, 0.52f, 1f, 0.17f);
                hr.sortingOrder = 7;
            }
        }

        private void Update()
        {
            if (manager == null || !manager.IsPlaying) return;
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            age += dt;
            Vector3 pos = transform.position;

            if (flashTimer > 0f)
            {
                flashTimer -= dt;
                sr.color = Color.Lerp(baseColor, Color.white, Mathf.Clamp01(flashTimer / 0.075f));
                if (flashTimer <= 0f) sr.color = baseColor;
            }

            switch (kind)
            {
                case EnemyKind.Scout:
                    pos.y -= (3.15f + Mathf.Min(0.7f, manager.WaveIndex * 0.045f)) * dt;
                    pos.x = startX + Mathf.Sin(age * 2.55f + phase) * 1.12f;
                    transform.rotation = Quaternion.Euler(0f, 0f, -Mathf.Cos(age * 2.55f + phase) * 11f);
                    break;
                case EnemyKind.Striker:
                    pos.y = Mathf.MoveTowards(pos.y, anchorY, 3.15f * dt);
                    pos.x = startX + Mathf.Sin(age * 1.65f + phase) * 1.28f;
                    if (age > 7.8f) pos.y -= 2.05f * dt;
                    transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Sin(age * 1.65f + phase) * 4.5f);
                    break;
                case EnemyKind.Tank:
                    pos.y = Mathf.MoveTowards(pos.y, anchorY, 1.55f * dt);
                    pos.x = startX + Mathf.Sin(age * 0.80f + phase) * 1.55f;
                    if (age > 13.0f) pos.y -= 1.42f * dt;
                    break;
                default:
                    pos.y = Mathf.MoveTowards(pos.y, anchorY, 1.85f * dt);
                    pos.x = startX + Mathf.Sin(age * 1.15f + phase) * 2.15f;
                    if (age > 13.5f) pos.y -= 1.75f * dt;
                    break;
            }
            transform.position = new Vector3(pos.x, pos.y, 0f);

            if (pos.y < -7.8f || pos.y > 11.5f || Mathf.Abs(pos.x) > 15f)
            {
                alive = false;
                Destroy(gameObject);
                return;
            }
            UpdateWeapons(dt, pos);
        }

        private void UpdateWeapons(float dt, Vector3 pos)
        {
            if (age < 0.85f || pos.y > 7.1f || pos.y < -6f) return;
            if (manager.Player == null || !manager.Player.gameObject.activeInHierarchy) return;
            fireTimer -= dt;
            if (fireTimer <= 0f)
            {
                switch (kind)
                {
                    case EnemyKind.Scout:
                        manager.FireEnemyFan(transform.position, 1, 0f, 5.0f, 0.12f, 1.16f);
                        fireTimer = 1.9f + Random.value * 0.6f;
                        break;
                    case EnemyKind.Striker:
                        manager.FireEnemyFan(transform.position, 3, 24f, 4.7f, 0.13f, 1.18f);
                        fireTimer = 1.65f + Random.value * 0.30f;
                        break;
                    case EnemyKind.Tank:
                        manager.FireEnemyFan(transform.position, 5, 44f, 4.25f, 0.14f, 1.22f);
                        fireTimer = 2.05f + Random.value * 0.25f;
                        break;
                    default:
                        manager.FireEnemyRing(transform.position, 11, 3.25f, age * 0.37f, 0.16f);
                        fireTimer = 2.55f + Random.value * 0.25f;
                        break;
                }
            }
            if (kind == EnemyKind.Elite)
            {
                altTimer -= dt;
                if (altTimer <= 0f)
                {
                    manager.FireEnemyFan(transform.position, 3, 17f, 4.15f, 0.13f, 1.17f);
                    altTimer = 1.55f + Random.value * 0.25f;
                }
            }
        }

        public void TakeDamage(int amount)
        {
            if (!alive) return;
            health -= amount;
            flashTimer = 0.075f;
            if (sr != null) sr.color = Color.white;
            if (health <= 0)
            {
                alive = false;
                manager.OnEnemyKilled(this, true);
                Destroy(gameObject);
            }
        }

        public void Ram()
        {
            if (!alive) return;
            alive = false;
            manager.OnEnemyKilled(this, true);
            Destroy(gameObject);
        }
    }
}
