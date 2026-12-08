using System;
using System.IO;
using SongGame;
using Unity.CodeEditor;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace SongGame.Editor
{
    public static class EnvironmentSetup
    {
        private const string ScenePath = "Assets/SongGame/Scenes/Playground.unity";
        private const string SpritePath = "Assets/SongGame/Art/Square.png";
        private const string MaterialPath = "Assets/SongGame/Art/Unlit.mat";
        private static string Root => Directory.GetParent(Application.dataPath).FullName;

        public static void Prepare()
        {
            if (!Application.unityVersion.StartsWith("6000.3."))
                throw new InvalidOperationException("Use the pinned Unity 6.3 LTS Editor.");
            if ((QualitySettings.renderPipeline ?? GraphicsSettings.defaultRenderPipeline) == null)
                throw new InvalidOperationException("The Universal 2D template must configure URP before preparation.");

            Directory.CreateDirectory("Assets/SongGame/Art");
            Directory.CreateDirectory("Assets/SongGame/Scenes");
            var texture = new Texture2D(16, 16, TextureFormat.RGBA32, false);
            var pixels = new Color[16 * 16];
            for (int index = 0; index < pixels.Length; index++) pixels[index] = Color.white;
            texture.SetPixels(pixels);
            texture.Apply();
            File.WriteAllBytes(SpritePath, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(SpritePath, ImportAssetOptions.ForceSynchronousImport);
            var importer = (TextureImporter)AssetImporter.GetAtPath(SpritePath);
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = 16f;
            importer.filterMode = FilterMode.Point;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpritePath);
            Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (shader == null) throw new InvalidOperationException("URP 2D unlit shader is unavailable.");
            Material material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, MaterialPath);
            }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 5.2f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.055f, 0.07f, 0.11f);
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);

            Block("Floor", Vector2.zero, new Vector2(17f, 9f), new Color(0.10f, 0.14f, 0.20f), 0, false, sprite, material);
            var wallColor = new Color(0.32f, 0.43f, 0.57f);
            Block("Top Wall", new Vector2(0f, 4.5f), new Vector2(17f, 1f), wallColor, 5, true, sprite, material);
            Block("Bottom Wall", new Vector2(0f, -4.5f), new Vector2(17f, 1f), wallColor, 5, true, sprite, material);
            Block("Left Wall", new Vector2(-8f, 0f), new Vector2(1f, 8f), wallColor, 5, true, sprite, material);
            Block("Right Wall", new Vector2(8f, 0f), new Vector2(1f, 8f), wallColor, 5, true, sprite, material);
            var player = Block("Player", new Vector2(-4f, 0f), new Vector2(0.9f, 0.9f), new Color(0.25f, 0.88f, 0.73f), 10, true, sprite, material);
            var body = player.AddComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            body.constraints = RigidbodyConstraints2D.FreezeRotation;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            player.AddComponent<PlayerMotor>();
            new GameObject("Environment Smoke Check").AddComponent<RuntimeSmoke>();

            PlayerSettings.companyName = "LocalDevelopment";
            PlayerSettings.productName = "SongGame";
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.defaultScreenWidth = 960;
            PlayerSettings.defaultScreenHeight = 540;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.runInBackground = true;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
            EditorSettings.serializationMode = SerializationMode.ForceText;
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            string code = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs/Microsoft VS Code/Code.exe");
            if (File.Exists(code)) CodeEditor.SetExternalScriptEditor(code);
            AssetDatabase.SaveAssets();
            Debug.Log("SONGGAME_PREPARE_OK " + ScenePath);
        }

        private static GameObject Block(string name, Vector2 position, Vector2 scale, Color color, int order, bool collider, Sprite sprite, Material material)
        {
            var gameObject = new GameObject(name);
            gameObject.transform.position = position;
            gameObject.transform.localScale = new Vector3(scale.x, scale.y, 1f);
            var renderer = gameObject.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sharedMaterial = material;
            renderer.color = color;
            renderer.sortingOrder = order;
            if (collider) gameObject.AddComponent<BoxCollider2D>();
            return gameObject;
        }

        public static void Verify()
        {
            int assertions = 0;
            Require(Mathf.Abs(PlayerMotor.MovementDelta(Vector2.one, 4f, 0.5f).magnitude - 2f) < 0.0001f, "Diagonal speed is normalized.", ref assertions);
            Require(PlayerMotor.MovementDelta(Vector2.zero, 4f, 1f) == Vector2.zero, "No input means no movement.", ref assertions);
            Require(PlayerMotor.MovementDelta(Vector2.right, 4f, 0f) == Vector2.zero, "Zero time means no movement.", ref assertions);
            Require(PlayerMotor.MovementDelta(Vector2.right, -1f, 1f) == Vector2.zero, "Negative speed is clamped.", ref assertions);
            Vector2 split = PlayerMotor.MovementDelta(Vector2.right, 4f, 0.02f) + PlayerMotor.MovementDelta(Vector2.right, 4f, 0.02f);
            Require((split - PlayerMotor.MovementDelta(Vector2.right, 4f, 0.04f)).sqrMagnitude < 0.000001f, "Movement is proportional to simulation time.", ref assertions);
            Require((QualitySettings.renderPipeline ?? GraphicsSettings.defaultRenderPipeline) != null, "URP is configured.", ref assertions);

            EditorSceneManager.OpenScene(ScenePath);
            var motor = Object.FindFirstObjectByType<PlayerMotor>();
            var body = motor.GetComponent<Rigidbody2D>();
            SimulationMode2D originalMode = Physics2D.simulationMode;
            float wallX;
            float retreatX;
            try
            {
                Physics2D.simulationMode = SimulationMode2D.Script;
                Physics2D.SyncTransforms();
                for (int index = 0; index < 180; index++)
                {
                    motor.Step(Vector2.right, 0.02f);
                    Physics2D.Simulate(0.02f);
                }
                wallX = body.position.x;
                Require(wallX > 6.8f && wallX < 7.2f, "The right wall blocks the Rigidbody2D.", ref assertions);
                for (int index = 0; index < 50; index++)
                {
                    motor.Step(Vector2.left, 0.02f);
                    Physics2D.Simulate(0.02f);
                }
                retreatX = body.position.x;
                Require(retreatX < wallX - 3.5f, "The player can move away from the wall.", ref assertions);
            }
            finally
            {
                Physics2D.simulationMode = originalMode;
            }

            Directory.CreateDirectory(Path.Combine(Root, "Reports"));
            File.WriteAllText(Path.Combine(Root, "Reports/editor-verification.json"), "{\"passed\":true,\"assertions\":" + assertions + ",\"unityVersion\":\"" + Application.unityVersion + "\"}");
            Debug.Log("SONGGAME_VERIFY_OK assertions=" + assertions);
        }

        private static void Require(bool condition, string message, ref int count)
        {
            if (!condition) throw new InvalidOperationException(message);
            count++;
        }

        public static void GenerateProjectFiles()
        {
            CodeEditor.CurrentEditor.SyncAll();
            Debug.Log("SONGGAME_PROJECT_FILES_OK");
        }

        public static void BuildWindows()
        {
            string output = Path.Combine(Root, "Builds/Windows/SongGame.exe");
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                target = BuildTarget.StandaloneWindows64,
                locationPathName = output,
                options = BuildOptions.Development
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException("Windows build failed: " + report.summary.result);
            Debug.Log("SONGGAME_WINDOWS_BUILD_OK bytes=" + report.summary.totalSize);
        }
    }
}
