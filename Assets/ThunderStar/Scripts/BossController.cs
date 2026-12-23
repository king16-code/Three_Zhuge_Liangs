using UnityEngine;

namespace ThunderStar
{
    /// <summary>Stage boss: the OMEGA Dreadnought. Three escalating bullet patterns.</summary>
    public class BossController : MonoBehaviour
    {
        public const int MaxHealth = 7600;
        private const float HoverY = 2.68f;
        private GameManager manager;
        private SpriteRenderer coreRenderer;
        private SpriteRenderer auraRenderer;
        private Color coreTint = new Color(0.93f, 0.92f, 1f, 1f);
        private float age;
        private float combatAge;
        private float fireTimer;
        private float ringTimer;
        private float podTimer;
        private float spiralTimer;
        private float spiralAngle;
        private float ringOffset;
        private float flashTimer;

        public int Health { get; private set; }
        public int Phase { get; private set; }
        public bool Defeated { get; private set; }
        public bool Entered { get; private set; }
        public float HealthFraction { get { return Mathf.Clamp01(Health / (float)MaxHealth); } }

        public void Init(GameManager game)
        {
            manager = game;
            Health = MaxHealth;
            Phase = 1;
            age = 0f;
            combatAge = 0f;
            fireTimer = 1.25f;
            ringTimer = 1.8f;
            podTimer = 1.3f;
            spiralTimer = 0.2f;
            transform.position = new Vector3(0f, 9.1f, 0f);

            GameObject aura = new GameObject("Dreadnought Aura");
            aura.transform.SetParent(transform, false);
            aura.transform.localPosition = new Vector3(0f, -0.1f, 0f);
            aura.transform.localScale = Vector3.one * 7f;
            auraRenderer = aura.AddComponent<SpriteRenderer>();
            auraRenderer.sprite = ProceduralArt.Glow;
            auraRenderer.color = new Color(1f, 0.25f, 0.18f, 0.23f);
            auraRenderer.sortingOrder = 5;

            AddPart("Wing L", "Boss_Wing", new Vector3(-1.82f, -0.02f, 0f), 2.92f, new Color(1f, 0.58f, 0.46f, 1f), false, 7);
            AddPart("Wing R", "Boss_Wing", new Vector3(1.82f, -0.02f, 0f), 2.92f, new Color(1f, 0.58f, 0.46f, 1f), true, 7);
            AddPart("Left Halo Pod", "Boss_Pod", new Vector3(-2.52f, -0.46f, 0f), 1.58f, new Color(1f, 0.86f, 0.78f, 1f), false, 9);
            AddPart("Right Halo Pod", "Boss_Pod", new Vector3(2.52f, -0.46f, 0f), 1.58f, new Color(1f, 0.86f, 0.78f, 1f), true, 9);
            coreRenderer = AddPart("Armored Core", "Boss_Core", Vector3.zero, 3.58f, coreTint, false, 10);

            for (int side = -1; side <= 1; side += 2)
            {
                GameObject engine = new GameObject(side < 0 ? "Left Engine Glow" : "Right Engine Glow");
                engine.transform.SetParent(transform, false);
                engine.transform.localPosition = new Vector3(side * 1.08f, -1.25f, 0f);
                engine.transform.localScale = Vector3.one * 1.45f;
                SpriteRenderer er = engine.AddComponent<SpriteRenderer>();
                er.sprite = ProceduralArt.Glow;
                er.color = new Color(1f, 0.42f, 0.16f, 0.80f);
                er.sortingOrder = 8;
            }
        }

        private SpriteRenderer AddPart(string partName, string resourceName, Vector3 localPosition, float scale, Color tint, bool flipX, int sortingOrder)
        {
            GameObject part = new GameObject(partName);
            part.transform.SetParent(transform, false);
            part.transform.localPosition = localPosition;
            part.transform.localScale = Vector3.one * scale;
            SpriteRenderer sr = part.AddComponent<SpriteRenderer>();
            sr.sprite = Resources.Load<Sprite>("Sprites/" + resourceName);
            sr.color = tint;
            sr.flipX = flipX;
            sr.sortingOrder = sortingOrder;
            return sr;
        }

        private void Update()
        {
            if (manager == null || !manager.IsPlaying || Defeated) return;
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            age += dt;

            if (flashTimer > 0f)
            {
                flashTimer -= dt;
                if (coreRenderer != null)
                {
                    coreRenderer.color = Color.Lerp(coreTint, Color.white, Mathf.Clamp01(flashTimer / 0.07f));
                    if (flashTimer <= 0f) coreRenderer.color = coreTint;
                }
            }
            if (auraRenderer != null)
            {
                float pulse = 0.5f + 0.5f * Mathf.Sin(age * 3.4f);
                auraRenderer.color = new Color(1f, 0.25f, 0.18f, 0.18f + 0.10f * pulse);
                auraRenderer.transform.localScale = Vector3.one * (6.8f + 0.45f * pulse);
            }

            Vector3 pos = transform.position;
            if (!Entered)
            {
                pos.x = Mathf.MoveTowards(pos.x, 0f, 3f * dt);
                pos.y = Mathf.MoveTowards(pos.y, HoverY, 1.65f * dt);
                transform.position = pos;
                if (pos.y <= HoverY + 0.001f)
                {
                    Entered = true;
                    combatAge = 0f;
                    fireTimer = 1.2f;
                    ringTimer = 1.85f;
                    podTimer = 1.35f;
                    spiralTimer = 0.2f;
                }
                return;
            }

            combatAge += dt;
            pos.x = Mathf.Sin(age * 0.62f) * 2.15f;
            pos.y = HoverY + Mathf.Sin(age * 1.13f) * 0.20f;
            transform.position = new Vector3(pos.x, pos.y, 0f);

            float fraction = HealthFraction;
            int newPhase = fraction > 0.65f ? 1 : fraction > 0.30f ? 2 : 3;
            if (newPhase > Phase)
            {
                Phase = newPhase;
                fireTimer = Mathf.Min(fireTimer, 0.85f);
                ringTimer = Mathf.Min(ringTimer, 0.75f);
                podTimer = Mathf.Min(podTimer, 0.65f);
                manager.OnBossPhaseChanged(Phase);
            }
            UpdateWeapons(dt);
        }

        private void UpdateWeapons(float dt)
        {
            fireTimer -= dt;
            if (fireTimer <= 0f)
            {
                if (Phase == 1)
                {
                    manager.FireEnemyFan(transform.position, 5, 27f, 4.55f, 0.135f, 1.05f);
                    fireTimer = 1.15f;
                }
                else if (Phase == 2)
                {
                    manager.FireEnemyFan(transform.position, 7, 35f, 4.90f, 0.14f, 1.07f);
                    fireTimer = 0.93f;
                }
                else
                {
                    manager.FireEnemyFan(transform.position, 9, 42f, 5.20f, 0.145f, 1.06f);
                    fireTimer = 0.74f;
                }
            }

            ringTimer -= dt;
            if (ringTimer <= 0f)
            {
                int count = Phase == 1 ? 10 : Phase == 2 ? 14 : 16;
                float speed = Phase == 1 ? 3.35f : Phase == 2 ? 3.75f : 4.10f;
                manager.FireEnemyRing(transform.position, count, speed, ringOffset, 0.165f);
                ringOffset += 0.23f;
                ringTimer = Phase == 1 ? 3.3f : Phase == 2 ? 2.55f : 2.05f;
            }

            podTimer -= dt;
            if (podTimer <= 0f)
            {
                Vector3 left = transform.TransformPoint(new Vector3(-2.52f, -0.46f, 0f));
                Vector3 right = transform.TransformPoint(new Vector3(2.52f, -0.46f, 0f));
                manager.FireEnemyFan(left, 1, 0f, 4.75f, 0.13f, 1.16f);
                manager.FireEnemyFan(right, 1, 0f, 4.75f, 0.13f, 1.16f);
                podTimer = Phase == 1 ? 1.95f : Phase == 2 ? 1.45f : 1.10f;
            }

            if (Phase >= 2)
            {
                spiralTimer -= dt;
                if (spiralTimer <= 0f)
                {
                    spiralAngle += Phase == 2 ? 0.195f : 0.245f;
                    manager.FireEnemySpiral(transform.position, spiralAngle, Phase == 2 ? 3.05f : 3.35f, 0.15f, Phase == 2 ? 2 : 4);
                    spiralTimer = Phase == 2 ? 0.125f : 0.105f;
                }
            }
        }

        public bool TestHit(Vector2 point, float bulletRadius)
        {
            if (!Entered || Defeated) return false;
            Vector2 center = transform.position;
            float dx = point.x - center.x;
            float dy = point.y - center.y;
            float hw = 3.25f + bulletRadius;
            float hh = 1.55f + bulletRadius;
            return (dx * dx) / (hw * hw) + (dy * dy) / (hh * hh) <= 1f;
        }

        public void TakeDamage(int amount)
        {
            if (Defeated || !Entered) return;
            Health = Mathf.Max(0, Health - amount);
            flashTimer = 0.07f;
            if (Health <= 0)
            {
                Defeated = true;
                manager.OnBossDefeated(this);
            }
        }
    }
}
