using UnityEngine;

namespace ThunderStar
{
    /// <summary>A tiny self-animating sprite used for flashes, sparks, rings and engine embers.</summary>
    public class FxSprite : MonoBehaviour
    {
        private SpriteRenderer sr;
        private Color color;
        private Vector3 velocity;
        private float startScale;
        private float endScale;
        private float lifetime;
        private float age;
        private float spin;
        private float damping;

        public void Setup(Sprite sprite, Color tint, float scaleStart, float scaleEnd, float life, Vector3 vel, float rotationSpeed, int order, float velocityDamping = 0f)
        {
            sr = gameObject.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = tint;
            sr.sortingOrder = order;
            color = tint;
            startScale = scaleStart;
            endScale = scaleEnd;
            lifetime = Mathf.Max(0.02f, life);
            velocity = vel;
            spin = rotationSpeed;
            damping = velocityDamping;
            transform.localScale = Vector3.one * startScale;
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            age += dt;
            float t = Mathf.Clamp01(age / lifetime);
            transform.position += velocity * dt;
            if (damping > 0f) velocity *= Mathf.Exp(-damping * dt);
            transform.Rotate(0f, 0f, spin * dt, Space.Self);
            transform.localScale = Vector3.one * Mathf.Lerp(startScale, endScale, t);
            Color c = color;
            c.a *= Mathf.Pow(1f - t, 1.25f);
            if (sr != null) sr.color = c;
            if (age >= lifetime) Destroy(gameObject);
        }
    }
}
