using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace ThunderStar.EditorTools
{
    /// <summary>Editor-side setup invoked over Unity MCP. Creates the playable scene and fixes texture imports.</summary>
    public static class ThunderShooterBuilder
    {
        [MenuItem("Thunder Star/Fix Sprite Imports")]
        public static string FixSpriteImports()
        {
            string spriteFolder = Path.Combine(Application.dataPath, "ThunderStar/Resources/Sprites");
            if (!Directory.Exists(spriteFolder)) return "Sprite folder missing: " + spriteFolder;
            int changed = 0;
            foreach (string file in Directory.GetFiles(spriteFolder, "*.png"))
            {
                string assetPath = "Assets" + file.Replace('\\', '/').Substring(Application.dataPath.Length);
                TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                if (importer == null) continue;
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 100f;
                importer.filterMode = FilterMode.Bilinear;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.maxTextureSize = 2048;
                importer.SaveAndReimport();
                changed++;
            }
            AssetDatabase.Refresh();
            AssetDatabase.SaveAssets();
            return "Configured " + changed + " sprites as uncompressed, point-100, single 2D sprites.";
        }

        [MenuItem("Thunder Star/Build Space Shooter Scene")]
        public static string BuildScene()
        {
            string scenePath = "Assets/Scenes/ThunderStar.unity";
            Directory.CreateDirectory(Path.Combine(Application.dataPath, "Scenes"));

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener), typeof(UniversalAdditionalCameraData));
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(0f, 0f, -10f);
            Camera cam = camGo.GetComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 6.2f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.006f, 0.008f, 0.025f, 1f);
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 100f;
            cam.depth = -1f;
            cam.allowHDR = true;
            UniversalAdditionalCameraData camData = camGo.GetComponent<UniversalAdditionalCameraData>();
            camData.renderPostProcessing = false;
            camData.renderShadows = false;
            camData.antialiasing = AntialiasingMode.None;

            GameObject lightGo = new GameObject("Global Light 2D");
            Light2D light2D = lightGo.AddComponent<Light2D>();
            light2D.lightType = Light2D.LightType.Global;
            light2D.color = Color.white;
            light2D.intensity = 1f;

            GameObject gameRoot = new GameObject("Game Root - THUNDER STAR");
            gameRoot.AddComponent<GameManager>();

            PlayerSettings.productName = "Thunder Star";
            PlayerSettings.companyName = "DSH Games";
            EditorSceneManager.MarkSceneDirty(scene);
            bool saved = EditorSceneManager.SaveScene(scene, scenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Selection.activeGameObject = gameRoot;
            return saved ? "Built and saved " + scenePath + " with Main Camera, Global Light 2D, and Game Root." : "Scene save failed.";
        }
    }
}
