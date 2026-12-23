using UnityEngine;

namespace ThunderStar
{
    /// <summary>Arcade projectile with a tiny mathematical hit radius (no physics engine required).</summary>
    public class Projectile : MonoBehaviour
    {
        public bool alive = true;
        public bool fromPlayer;
        public Vector2 velocity;
        public float radius;
        public int damage;
        private float age;
        private float maxLife;
        private GameManager manager;

        public void Setup(GameManager game, bool friendly, Vector2 moveVelocity, float hitRadius, int damageValue, string spriteResource, Color tint, float scale, float lifetime, Sprite spriteOverride = null)
        {
            manager = game;
            fromPlayer = friendly;
            velocity = moveVelocity;
            radius = hitRadius;
            damage = damageValue;
            maxLife = lifetime;
            age = 0f;
            alive = true;
            SpriteRenderer sr = gameObject.AddComponent<SpriteRenderer>();
            sr.sprite = spriteOverride != null ? spriteOverride : Resources.Load<Sprite>("Sprites/" + spriteResource);
            sr.color = tint;
            sr.sortingOrder = friendly ? 24 : 23;
            transform.localScale = Vector3.one * scale;
            transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(moveVelocity.y, moveVelocity.x) * Mathf.Rad2Deg - 90f);
        }

        private void Update()
        {
            if (manager == null || !manager.IsPlaying) return;
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            age += dt;
            transform.position += (Vector3)(velocity * dt);
            if (age > maxLife || Mathf.Abs(transform.position.x) > 15f || Mathf.Abs(transform.position.y) > 9.5f)
            {
                Kill();
            }
        }

        public void Kill()
        {
            if (!alive) return;
            alive = false;
            Destroy(gameObject);
        }
    }
}
