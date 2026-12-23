using UnityEngine;

namespace ThunderStar
{
    public class Pickup : MonoBehaviour
    {
        public bool alive = true;
        public PickupKind kind;
        private GameManager manager;
        private float age;
        private float phase;
        private float fallSpeed = 1.35f;
        private float topY;
        private SpriteRenderer sr;

        public void Setup(GameManager game, PickupKind pickupType, Vector3 startPosition)
        {
            manager = game;
            kind = pickupType;
            transform.position = startPosition;
            topY = startPosition.y;
            phase = startPosition.x * 1.73f;
            string spriteName = pickupType == PickupKind.Weapon ? "Powerup_Weapon" : pickupType == PickupKind.Shield ? "Powerup_Shield" : "Powerup_Life";
            sr = gameObject.AddComponent<SpriteRenderer>();
            sr.sprite = Resources.Load<Sprite>("Sprites/" + spriteName);
            sr.sortingOrder = 28;
            transform.localScale = Vector3.one * 1.45f;

            Color haloColor = pickupType == PickupKind.Weapon ? new Color(0.32f, 0.78f, 1f, 0.7f) : pickupType == PickupKind.Shield ? new Color(0.42f, 1f, 0.55f, 0.7f) : new Color(1f, 0.38f, 0.35f, 0.7f);
            GameObject halo = new GameObject("Pickup Halo");
            halo.transform.SetParent(transform, false);
            halo.transform.localScale = Vector3.one * 1.9f;
            var haloRenderer = halo.AddComponent<SpriteRenderer>();
            haloRenderer.sprite = ProceduralArt.Glow;
            haloRenderer.color = haloColor;
            haloRenderer.sortingOrder = 27;
        }

        private void Update()
        {
            if (manager == null || !manager.IsPlaying) return;
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            age += dt;
            Vector3 pos = transform.position;
            pos.y -= fallSpeed * dt;
            if (manager.Player != null && manager.Player.gameObject.activeInHierarchy)
            {
                Vector2 toPlayer = (Vector2)manager.Player.transform.position - (Vector2)pos;
                float dist = toPlayer.magnitude;
                if (dist < 2.6f)
                {
                    pos = Vector2.MoveTowards(pos, manager.Player.transform.position, (6.0f + (2.6f - dist) * 4f) * dt);
                }
            }
            pos.x += Mathf.Sin(age * 3f + phase) * 0.12f * dt;
            transform.position = pos;
            sr.color = new Color(1f, 1f, 1f, 0.8f + 0.2f * Mathf.Sin(age * 6f));
            transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Sin(age * 2.2f) * 8f);
            if (pos.y < -7.3f)
            {
                alive = false;
                Destroy(gameObject);
            }
        }
    }
}
