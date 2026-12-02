using System.IO;
using FeatherQR;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace FeatherQRSample.Editor
{
    /// <summary>
    /// Creates the demo scene and builds Windows players. Each step has a menu item, and a build runs from the command line with
    /// <c>Unity -batchmode -quit -projectPath . -executeMethod FeatherQRSample.Editor.SampleBuild.BuildIL2CPP</c>,
    /// or <c>BuildMono</c> before Unity 7 and <c>BuildCoreCLR</c> from Unity 7.
    /// </summary>
    public static class SampleBuild
    {
        private const string Folder = "Assets/FeatherQRSample";
        private const string ScenePath = Folder + "/Demo.unity";

        [MenuItem("FeatherQR/Create Demo Scene")]
        public static void CreateDemoScene()
        {
            var urp = GraphicsSettings.currentRenderPipeline != null;
            var unlit = CreateMaterial("QR Unlit", urp ? "Universal Render Pipeline/Unlit" : "Unlit/Texture", Color.white);
            var blocks = CreateMaterial("QR Blocks", urp ? "Universal Render Pipeline/Lit" : "Standard", new Color32(0x10, 0x20, 0x50, 0xFF));
            // Matte, so the sky does not reflect off the dark modules and light them up.
            blocks.SetFloat(urp ? "_Smoothness" : "_Glossiness", 0f);
            EditorUtility.SetDirty(blocks);
            var plate = CreateMaterial("QR Plate", urp ? "Universal Render Pipeline/Unlit" : "Unlit/Color", Color.white);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camera = new GameObject("Main Camera", typeof(Camera)) { tag = "MainCamera" }.GetComponent<Camera>();
            camera.transform.position = new Vector3(0, 0, -10);
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.16f, 0.18f, 0.22f);
            camera.fieldOfView = 50;

            var light = new GameObject("Directional Light", typeof(Light)).GetComponent<Light>();
            light.type = LightType.Directional;
            light.transform.rotation = Quaternion.Euler(40, -30, 0);

            // 2D: uGUI images in a screen-space canvas.
            var canvas = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler)).GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            AddRawImage(canvas.transform, "QR Code (RawImage)", "2D: uGUI RawImage", QRCodeView.SymbolType.StandardQR, new Vector2(30, 30), new Vector2(220, 220));
            AddRawImage(canvas.transform, "rMQR (RawImage)", "2D: rMQR in uGUI", QRCodeView.SymbolType.RmQR, new Vector2(290, 30), new Vector2(480, 90));

            // 2D: a sprite in the world.
            var sprite = new GameObject("Micro QR (SpriteRenderer)", typeof(SpriteRenderer), typeof(QRCodeView));
            sprite.transform.position = new Vector3(-5.2f, 0.8f, 0);
            Configure(sprite.GetComponent<QRCodeView>(), "2D sprite", QRCodeView.SymbolType.MicroQR, pixelsPerModule: 1, ModuleStyle.Square, ("spriteWidth", 3.2f));

            // 3D: a texture on a quad that faces away from the camera a little.
            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = "QR Code (Quad)";
            Object.DestroyImmediate(quad.GetComponent<Collider>());
            quad.GetComponent<MeshRenderer>().sharedMaterial = unlit;
            quad.transform.SetPositionAndRotation(new Vector3(0, 0.8f, 0), Quaternion.Euler(0, 30, 0));
            quad.transform.localScale = Vector3.one * 3.4f;
            Configure(quad.AddComponent<QRCodeView>(), "3D: textured quad", QRCodeView.SymbolType.StandardQR, pixelsPerModule: 16, ModuleStyle.Circle);

            // 3D: the module rectangles as blocks in front of a plate.
            // Turned toward the camera: seen far from the front, the block sides cover the light modules beside them.
            var symbol = new GameObject("QR Code (Blocks)", typeof(MeshFilter), typeof(MeshRenderer));
            symbol.GetComponent<MeshRenderer>().sharedMaterial = blocks;
            symbol.transform.SetPositionAndRotation(new Vector3(5.2f, 0.8f, 0), Quaternion.Euler(10, 8, 0));
            var back = GameObject.CreatePrimitive(PrimitiveType.Quad);
            back.name = "Plate";
            Object.DestroyImmediate(back.GetComponent<Collider>());
            back.GetComponent<MeshRenderer>().sharedMaterial = plate;
            back.transform.SetParent(symbol.transform, false);
            var qrBlocks = symbol.AddComponent<QRCodeBlocks>();
            var serialized = new SerializedObject(qrBlocks);
            serialized.FindProperty("text").stringValue = "3D: module blocks";
            serialized.FindProperty("size").floatValue = 3.4f;
            serialized.FindProperty("depthInModules").floatValue = 0.5f;
            serialized.FindProperty("backPlate").objectReferenceValue = back.transform;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            qrBlocks.Refresh();

            // Decoding: a camera panel that stays off until someone turns it on, and the screen reader with an imported texture to read.
            var cameraPanel = new GameObject("Camera (RawImage)", typeof(RectTransform), typeof(RawImage), typeof(CameraReader));
            var cameraRect = (RectTransform)cameraPanel.transform;
            cameraRect.SetParent(canvas.transform, false);
            cameraRect.anchorMin = cameraRect.anchorMax = cameraRect.pivot = new Vector2(1, 0);
            cameraRect.anchoredPosition = new Vector2(-30, 30);
            cameraRect.sizeDelta = new Vector2(400, 225);
            cameraPanel.SetActive(false);

            var reader = new GameObject("Screen Reader", typeof(ScreenReader)).GetComponent<ScreenReader>();
            var readerProperties = new SerializedObject(reader);
            var textures = readerProperties.FindProperty("textures");
            textures.arraySize = 1;
            textures.GetArrayElementAtIndex(0).objectReferenceValue = CreateTextureAsset("Imported texture");
            readerProperties.FindProperty("cameraReader").objectReferenceValue = cameraPanel.GetComponent<CameraReader>();
            readerProperties.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            Debug.Log($"Created {ScenePath} ({(urp ? "URP" : "Built-in render pipeline")})");
        }

#if UNITY_7000_0_OR_NEWER
        [MenuItem("FeatherQR/Build Windows Player (CoreCLR)")]
        public static void BuildCoreCLR() => Build(ScriptingImplementation.CoreCLR, "CoreCLR");
#else
        [MenuItem("FeatherQR/Build Windows Player (Mono)")]
        public static void BuildMono() => Build(ScriptingImplementation.Mono2x, "Mono");
#endif

        [MenuItem("FeatherQR/Build Windows Player (IL2CPP)")]
        public static void BuildIL2CPP() => Build(ScriptingImplementation.IL2CPP, "IL2CPP");

        private static void Build(ScriptingImplementation backend, string name)
        {
            if (!File.Exists(ScenePath))
                CreateDemoScene();

            PlayerSettings.productName = "FeatherQR Sample";
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.resizableWindow = false;
            PlayerSettings.runInBackground = true;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, backend);

            var output = Path.GetFullPath(Path.Combine("Builds", Application.unityVersion, name, "FeatherQRSample.exe"));
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = output,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None,
            });
            var summary = report.summary;
            Debug.Log($"Build {name}: {summary.result}, {summary.totalErrors} errors, {summary.totalTime.TotalSeconds:F0} s, {output}");
            if (summary.result != BuildResult.Succeeded && Application.isBatchMode)
                EditorApplication.Exit(1);
        }

        private static void AddRawImage(Transform canvas, string name, string text, QRCodeView.SymbolType type, Vector2 position, Vector2 size)
        {
            var image = new GameObject(name, typeof(RectTransform), typeof(RawImage), typeof(QRCodeView));
            var rect = (RectTransform)image.transform;
            rect.SetParent(canvas, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.zero;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            Configure(image.GetComponent<QRCodeView>(), text, type, pixelsPerModule: 1, ModuleStyle.Square);
        }

        private static void Configure(QRCodeView view, string text, QRCodeView.SymbolType type, int pixelsPerModule, ModuleStyle style, (string Name, float Value)? extra = null)
        {
            var serialized = new SerializedObject(view);
            serialized.FindProperty("text").stringValue = text;
            serialized.FindProperty("symbology").enumValueIndex = (int)type;
            serialized.FindProperty("pixelsPerModule").intValue = pixelsPerModule;
            serialized.FindProperty("moduleStyle").enumValueIndex = (int)style;
            if (extra is { } property)
                serialized.FindProperty(property.Name).floatValue = property.Value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            view.Refresh();
        }

        /// <summary>
        /// Saves a QR Code whose text is <paramref name="name"/> as a PNG asset, imported the way Unity imports any image (compressed), with Read/Write on so scripts can read its pixels.
        /// </summary>
        private static Texture2D CreateTextureAsset(string name)
        {
            var path = $"{Folder}/{name}.png";
            File.WriteAllBytes(path, SymbolImageWriter.GetPngBytes(QRCodeGenerator.Create(name, QREccLevel.M), new SymbolImageOptions { ModulePixelSize = 6 }));
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.isReadable = true;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Material CreateMaterial(string name, string shaderName, Color color)
        {
            var shader = Shader.Find(shaderName);
            if (shader == null)
                throw new System.InvalidOperationException($"Shader {shaderName} is not in this project.");
            var material = new Material(shader) { color = color };
            var path = $"{Folder}/{name}.mat";
            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }
    }
}
