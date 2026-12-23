using System.Collections.Generic;
using UnityEngine;

namespace ThunderStar
{
    /// <summary>Procedurally generated, endlessly scrolling deep-space backdrop.</summary>
    public class SpaceBackground : MonoBehaviour
    {
        private struct Layer
        {
            public Transform transform;
            public float speed;
            public float height;
        }

        private GameManager manager;
        private readonly List<Layer> layers = new List<Layer>();
        private readonly List<Transform> clouds = new List<Transform>();
        private readonly List<float> cloudSpeeds = new List<float>();
        private Transform planet;
        private Transform moon;
        private const int TextureSize = 1024;
        private const float TileHeight = 32f;
        private const float PixelsPerUnit = 100f;

        public void Init(GameManager game)
        {
            manager = game;
            BuildNebula();
            BuildPlanetAndMoon();
            BuildStarLayer("Far Stars", 11, 360, 0.55f, 1.15f, 0.28f, 0.72f,
                new[] { new Color(0.72f, 0.82f, 1f), new Color(0.56f, 0.70f, 1f), new Color(0.90f, 0.90f, 1f), new Color(0.56f, 0.92f, 1f) }, 0.34f, -100);
            BuildStarLayer("Mid Stars", 23, 170, 0.85f, 1.65f, 0.45f, 0.95f,
                new[] { new Color(1f, 1f, 1f), new Color(0.65f, 0.88f, 1f), new Color(0.78f, 0.76f, 1f), new Color(1f, 0.90f, 0.72f) }, 0.82f, -98);
            BuildStarLayer("Near Stars", 37, 62, 1.45f, 2.55f, 0.68f, 1f,
                new[] { new Color(1f, 1f, 1f), new Color(0.60f, 0.92f, 1f), new Color(1f, 0.82f, 0.62f), new Color(0.84f, 0.76f, 1f) }, 1.55f, -97, true);
            BuildStreakLayer();
        }

        private float SpeedScale
        {
            get
            {
                if (manager == null) return 1f;
                switch (manager.State)
                {
                    case GameState.Title: return 0.70f;
                    case GameState.Playing: return manager.BossActive ? 1.28f : 1f;
                    case GameState.Paused: return 0f;
                    case GameState.GameOver: return 0.35f;
                    case GameState.Victory: return 0.55f;
                }
                return 1f;
            }
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            float scale = SpeedScale;
            if (dt <= 0f || scale <= 0f) return;

            for (int i = 0; i < layers.Count; i++)
            {
                Layer layer = layers[i];
                Vector3 p = layer.transform.localPosition;
                p.y -= layer.speed * dt * scale;
                if (p.y <= -layer.height) p.y += layer.height;
                layer.transform.localPosition = p;
            }

            for (int i = 0; i < clouds.Count; i++)
            {
                Vector3 p = clouds[i].localPosition;
                p.y -= cloudSpeeds[i] * dt * scale;
                if (p.y < -26f) p.y += 52f;
                p.x += Mathf.Sin(Time.unscaledTime * 0.07f + i * 1.9f) * 0.05f * dt;
                clouds[i].localPosition = p;
            }

            if (planet != null) planet.Rotate(0f, 0f, -2.0f * dt * scale, Space.Self);
            if (moon != null) moon.Rotate(0f, 0f, 3.2f * dt * scale, Space.Self);
        }

        private void BuildNebula()
        {
            GameObject root = new GameObject("Nebula Drift");
            root.transform.SetParent(transform, false);
            Color[] colors =
            {
                new Color(0.34f, 0.12f, 0.66f, 0.16f),
                new Color(0.05f, 0.38f, 0.56f, 0.13f),
                new Color(0.22f, 0.16f, 0.64f, 0.14f),
                new Color(0.52f, 0.11f, 0.40f, 0.09f),
                new Color(0.04f, 0.38f, 0.44f, 0.10f)
            };
            float[] xs = { -7.6f, 7.2f, -1.3f, 10.0f, -11.5f };
            float[] ys = { 3.2f, 5.4f, -8.8f, -11.4f, -14.0f };
            float[] sizes = { 25f, 29f, 28f, 24f, 22f };
            float[] speeds = { 0.18f, 0.24f, 0.20f, 0.14f, 0.22f };
            for (int i = 0; i < colors.Length; i++)
            {
                GameObject cloud = new GameObject("Nebula Cloud " + (i + 1));
                cloud.transform.SetParent(root.transform, false);
                cloud.transform.localPosition = new Vector3(xs[i], ys[i], 0f);
                cloud.transform.localScale = Vector3.one * (sizes[i] / 1.28f);
                SpriteRenderer sr = cloud.AddComponent<SpriteRenderer>();
                sr.sprite = ProceduralArt.Glow;
                sr.color = colors[i];
                sr.sortingOrder = -102;
                clouds.Add(cloud.transform);
                cloudSpeeds.Add(speeds[i]);
            }
        }

        private void BuildPlanetAndMoon()
        {
            GameObject p = new GameObject("Ringed Gas Giant");
            p.transform.SetParent(transform, false);
            p.transform.localPosition = new Vector3(5.75f, 3.62f, 0f);
            p.transform.localScale = Vector3.one * 1.22f;
            SpriteRenderer psr = p.AddComponent<SpriteRenderer>();
            psr.sprite = MakePlanetSprite(512, 1.7f, new Color(0.19f, 0.16f, 0.50f), new Color(0.26f, 0.55f, 0.72f), new Color(0.40f, 0.80f, 1.0f));
            psr.color = new Color(1f, 1f, 1f, 0.90f);
            psr.sortingOrder = -99;
            planet = p.transform;

            GameObject m = new GameObject("Ice Moon");
            m.transform.SetParent(transform, false);
            m.transform.localPosition = new Vector3(-7.35f, 4.15f, 0f);
            m.transform.localScale = Vector3.one * 1.05f;
            SpriteRenderer msr = m.AddComponent<SpriteRenderer>();
            msr.sprite = MakePlanetSprite(256, 4.1f, new Color(0.20f, 0.30f, 0.45f), new Color(0.42f, 0.68f, 0.80f), new Color(0.50f, 0.88f, 1.0f));
            msr.color = new Color(1f, 1f, 1f, 0.78f);
            msr.sortingOrder = -99;
            moon = m.transform;
        }

        private Sprite MakePlanetSprite(int size, float seed, Color baseColor, Color bandColor, Color rimColor)
        {
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.name = "Procedural Planet " + seed;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = FilterMode.Bilinear;
            Color[] pixels = new Color[size * size];
            float radius = 0.77f;
            Vector3 lightDir = new Vector3(-0.50f, 0.42f, 0.76f).normalized;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float ux = (x + 0.5f) / size * 2f - 1f;
                    float uy = (y + 0.5f) / size * 2f - 1f;
                    float r = Mathf.Sqrt(ux * ux + uy * uy);
                    if (r <= radius)
                    {
                        float nx = ux / radius;
                        float ny = uy / radius;
                        float nz = Mathf.Sqrt(Mathf.Max(0f, 1f - nx * nx - ny * ny));
                        float ndl = Mathf.Clamp01(nx * lightDir.x + ny * lightDir.y + nz * lightDir.z);
                        float lighting = 0.09f + Mathf.Pow(ndl, 0.82f) * 1.03f;
                        float band = Mathf.Sin(ny * 19f + Mathf.Sin(nx * 2.8f + ny * 4.5f + seed) * 1.15f + seed) * 0.5f + 0.5f;
                        float stripe = Mathf.Sin(ny * 43f + nx * 1.6f + seed * 3f) * 0.5f + 0.5f;
                        Color lit = Color.Lerp(baseColor * 0.22f, baseColor * 1.22f, lighting);
                        lit = Color.Lerp(lit, bandColor * (0.18f + lighting), band * 0.32f);
                        lit = Color.Lerp(lit, bandColor * (0.18f + lighting), stripe * 0.12f);
                        float rim = Mathf.Pow(1f - nz, 2.7f) * (0.25f + 0.75f * Mathf.Clamp01(1f - ny * 0.9f + nx * 0.25f));
                        lit += rimColor * rim * 0.85f;
                        float spec = Mathf.Exp(-((nx + 0.28f) * (nx + 0.28f) * 32f + (ny - 0.26f) * (ny - 0.26f) * 32f));
                        lit += new Color(0.40f, 0.55f, 0.62f) * spec * 0.38f;
                        lit.a = 1f;
                        pixels[y * size + x] = lit;
                    }
                    else if (r < radius * 1.16f)
                    {
                        float h = Mathf.Clamp01(1f - Mathf.InverseLerp(radius, radius * 1.16f, r));
                        Color halo = rimColor;
                        halo.a = h * h * 0.30f;
                        pixels[y * size + x] = halo;
                    }
                    else
                    {
                        pixels[y * size + x] = new Color(0f, 0f, 0f, 0f);
                    }
                }
            }
            texture.SetPixels(pixels);
            texture.Apply(false, false);
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }

        private void BuildStarLayer(string layerName, int seed, int count, float minRadius, float maxRadius, float minAlpha, float maxAlpha, Color[] palette, float speed, int sortingOrder, bool sparkle = false)
        {
            System.Random rng = new System.Random(seed);
            Color[] pixels = new Color[TextureSize * TextureSize];
            for (int i = 0; i < count; i++)
            {
                int cx = rng.Next(10, TextureSize - 10);
                int cy = rng.Next(10, TextureSize - 10);
                float radius = Mathf.Lerp(minRadius, maxRadius, (float)rng.NextDouble());
                float alpha = Mathf.Lerp(minAlpha, maxAlpha, (float)rng.NextDouble());
                Color color = palette[rng.Next(palette.Length)];
                DrawStar(pixels, cx, cy, radius, color, alpha);
                if (sparkle && rng.NextDouble() < 0.34)
                {
                    DrawSparkle(pixels, cx, cy, radius * 4.3f, color, alpha * 0.45f);
                }
            }
            Texture2D texture = CreateTexture(layerName + " Texture", pixels);
            Sprite sprite = Sprite.Create(texture, new Rect(0, 0, TextureSize, TextureSize), new Vector2(0.5f, 0.5f), PixelsPerUnit, 0, SpriteMeshType.FullRect);
            Transform parent = new GameObject(layerName).transform;
            parent.SetParent(transform, false);
            float scale = TileHeight / (TextureSize / PixelsPerUnit);
            for (int i = 0; i < 2; i++)
            {
                GameObject tile = new GameObject(layerName + " Tile " + i);
                tile.transform.SetParent(parent, false);
                tile.transform.localPosition = new Vector3(0f, i * TileHeight, 0f);
                tile.transform.localScale = new Vector3(scale, scale, 1f);
                SpriteRenderer sr = tile.AddComponent<SpriteRenderer>();
                sr.sprite = sprite;
                sr.sortingOrder = sortingOrder;
            }
            layers.Add(new Layer { transform = parent, speed = speed, height = TileHeight });
        }

        private Texture2D CreateTexture(string textureName, Color[] pixels)
        {
            Texture2D texture = new Texture2D(TextureSize, TextureSize, TextureFormat.RGBA32, false);
            texture.name = textureName;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = FilterMode.Bilinear;
            texture.SetPixels(pixels);
            texture.Apply(false, false);
            return texture;
        }

        private void BuildStreakLayer()
        {
            System.Random rng = new System.Random(101);
            Color[] pixels = new Color[TextureSize * TextureSize];
            for (int i = 0; i < 28; i++)
            {
                int cx = rng.Next(16, TextureSize - 16);
                int length = rng.Next(34, 150);
                int top = rng.Next(length + 12, TextureSize - 12);
                int width = rng.NextDouble() < 0.35 ? 2 : 1;
                float alpha = Mathf.Lerp(0.10f, 0.34f, (float)rng.NextDouble());
                Color col = rng.NextDouble() < 0.5 ? new Color(0.68f, 0.88f, 1f) : new Color(1f, 0.86f, 0.70f);
                for (int k = 0; k < length; k++)
                {
                    float t = k / (float)length;
                    float a = alpha * Mathf.Pow(t, 1.7f);
                    for (int dx = 0; dx < width; dx++)
                    {
                        int idx = (top - k) * TextureSize + Mathf.Clamp(cx + dx, 0, TextureSize - 1);
                        Blend(pixels, idx, col, a);
                    }
                }
            }
            Texture2D texture = CreateTexture("Ion Streaks Texture", pixels);
            Sprite sprite = Sprite.Create(texture, new Rect(0, 0, TextureSize, TextureSize), new Vector2(0.5f, 0.5f), PixelsPerUnit, 0, SpriteMeshType.FullRect);
            Transform parent = new GameObject("Ion Streaks").transform;
            parent.SetParent(transform, false);
            float scale = TileHeight / (TextureSize / PixelsPerUnit);
            for (int i = 0; i < 2; i++)
            {
                GameObject tile = new GameObject("Ion Streaks Tile " + i);
                tile.transform.SetParent(parent, false);
                tile.transform.localPosition = new Vector3(0f, i * TileHeight, 0f);
                tile.transform.localScale = new Vector3(scale, scale, 1f);
                SpriteRenderer sr = tile.AddComponent<SpriteRenderer>();
                sr.sprite = sprite;
                sr.sortingOrder = -96;
            }
            layers.Add(new Layer { transform = parent, speed = 5.8f, height = TileHeight });
        }

        private static void DrawStar(Color[] pixels, int cx, int cy, float radius, Color color, float alpha)
        {
            int extent = Mathf.CeilToInt(radius * 3f + 2f);
            for (int dy = -extent; dy <= extent; dy++)
            {
                for (int dx = -extent; dx <= extent; dx++)
                {
                    int x = cx + dx;
                    int y = cy + dy;
                    if (x < 0 || x >= TextureSize || y < 0 || y >= TextureSize) continue;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float core = Mathf.Clamp01((radius + 0.45f - d) / 0.95f);
                    float halo = Mathf.Exp(-(d * d) / (radius * radius * 3.5f)) * 0.30f;
                    float a = Mathf.Max(core, halo) * alpha;
                    if (a > 0.002f) Blend(pixels, y * TextureSize + x, color, a);
                }
            }
        }

        private static void DrawSparkle(Color[] pixels, int cx, int cy, float armLength, Color color, float alpha)
        {
            int len = Mathf.CeilToInt(armLength);
            for (int k = 1; k <= len; k++)
            {
                float a = alpha * Mathf.Pow(1f - k / (float)(len + 1), 2.0f);
                for (int w = 0; w < 2; w++)
                {
                    int off = w == 0 ? 0 : 1;
                    int x1 = cx + k;
                    int x2 = cx - k;
                    int y1 = cy + k;
                    int y2 = cy - k;
                    if (x1 + off < TextureSize) Blend(pixels, (cy + off) * TextureSize + x1 + off, color, a);
                    if (x2 - off >= 0) Blend(pixels, (cy - off) * TextureSize + x2 - off, color, a);
                    if (y1 + off < TextureSize) Blend(pixels, (y1 + off) * TextureSize + cx + off, color, a);
                    if (y2 - off >= 0) Blend(pixels, (y2 - off) * TextureSize + cx - off, color, a);
                }
            }
        }

        private static void Blend(Color[] pixels, int index, Color source, float alpha)
        {
            alpha = Mathf.Clamp01(alpha);
            if (alpha <= 0f) return;
            Color dst = pixels[index];
            float outA = alpha + dst.a * (1f - alpha);
            if (outA <= 0.0001f) return;
            pixels[index] = new Color(
                (source.r * alpha + dst.r * dst.a * (1f - alpha)) / outA,
                (source.g * alpha + dst.g * dst.a * (1f - alpha)) / outA,
                (source.b * alpha + dst.b * dst.a * (1f - alpha)) / outA,
                outA);
        }
    }
}
