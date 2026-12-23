using System.Collections.Generic;
using UnityEngine;

namespace ThunderStar
{
    /// <summary>Small, cached, code-generated textures used for glows, sparks and UI art.</summary>
    public static class ProceduralArt
    {
        private static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

        private static Sprite Make(string key, int width, int height, System.Func<float, float, Color> pixel)
        {
            Sprite sprite;
            if (Cache.TryGetValue(key, out sprite) && sprite != null) return sprite;
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.name = key;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = FilterMode.Bilinear;
            var pixels = new Color[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float u = (x + 0.5f) / width * 2f - 1f;
                    float v = (y + 0.5f) / height * 2f - 1f;
                    pixels[y * width + x] = pixel(u, v);
                }
            }
            texture.SetPixels(pixels);
            texture.Apply(false, false);
            sprite = Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
            sprite.name = key;
            Cache[key] = sprite;
            return sprite;
        }

        public static Sprite Glow
        {
            get
            {
                return Make("ps_glow", 128, 128, (u, v) =>
                {
                    float r = Mathf.Sqrt(u * u + v * v);
                    float a = Mathf.Pow(Mathf.Clamp01(1f - r), 2.2f);
                    return new Color(1f, 1f, 1f, a);
                });
            }
        }

        public static Sprite Ring
        {
            get
            {
                return Make("ps_ring", 128, 128, (u, v) =>
                {
                    float r = Mathf.Sqrt(u * u + v * v);
                    float band = Mathf.Exp(-Mathf.Pow((r - 0.78f) / 0.052f, 2f));
                    float inner = Mathf.Pow(Mathf.Clamp01(1f - r), 4f) * 0.10f;
                    return new Color(1f, 1f, 1f, Mathf.Clamp01(band + inner));
                });
            }
        }

        public static Sprite Dot
        {
            get
            {
                return Make("ps_dot", 32, 32, (u, v) =>
                {
                    float r = Mathf.Sqrt(u * u + v * v);
                    float a = Mathf.Pow(Mathf.Clamp01(1f - r), 1.5f);
                    return new Color(1f, 1f, 1f, a);
                });
            }
        }

        public static Sprite Spark
        {
            get
            {
                return Make("ps_spark", 64, 64, (u, v) =>
                {
                    float ax = Mathf.Abs(u);
                    float ay = Mathf.Abs(v);
                    float core = Mathf.Pow(Mathf.Clamp01(1f - Mathf.Sqrt(u * u + v * v)), 3f);
                    float h = Mathf.Exp(-ay * 26f) * Mathf.Pow(Mathf.Clamp01(1f - ax), 2.2f);
                    float w = Mathf.Exp(-ax * 26f) * Mathf.Pow(Mathf.Clamp01(1f - ay), 2.2f);
                    return new Color(1f, 1f, 1f, Mathf.Clamp01(core + h + w));
                });
            }
        }

        public static Sprite Orb
        {
            get
            {
                return Make("ps_orb", 64, 64, (u, v) =>
                {
                    float r = Mathf.Sqrt(u * u + v * v);
                    float halo = Mathf.Pow(Mathf.Clamp01(1f - r), 2.0f);
                    float core = Mathf.Clamp01((0.34f - r) / 0.12f);
                    float ring = Mathf.Exp(-Mathf.Pow((r - 0.42f) / 0.075f, 2f));
                    Color outer = new Color(1f, 0.22f, 0.18f, halo * 0.65f);
                    Color mid = new Color(1f, 0.56f, 0.22f, Mathf.Clamp01(halo * 0.65f + ring * 0.9f));
                    Color hot = new Color(1f, 0.97f, 0.82f, core);
                    Color result = Color.Lerp(outer, mid, Mathf.Clamp01(ring + core));
                    result = Color.Lerp(result, hot, core);
                    result.a = Mathf.Clamp01(Mathf.Max(Mathf.Max(outer.a, mid.a), hot.a));
                    return result;
                });
            }
        }

        public static Sprite Vignette
        {
            get
            {
                return Make("ui_vignette", 256, 144, (u, v) =>
                {
                    float r = Mathf.Sqrt(u * u * 0.95f + v * v * 0.90f);
                    float a = Mathf.SmoothStep(0.5f, 1.25f, r) * 0.72f;
                    return new Color(0.005f, 0.008f, 0.025f, a);
                });
            }
        }

        public static Sprite WhitePanel
        {
            get
            {
                return Make("ui_white_panel", 8, 8, (u, v) =>
                {
                    float edge = Mathf.Min(Mathf.Clamp01((1f - Mathf.Abs(u)) * 4f), Mathf.Clamp01((1f - Mathf.Abs(v)) * 4f));
                    return new Color(1f, 1f, 1f, Mathf.Clamp01(edge) * 0.95f);
                });
            }
        }
    }
}
