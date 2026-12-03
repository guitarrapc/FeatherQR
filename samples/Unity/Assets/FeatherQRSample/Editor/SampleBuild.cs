using System.IO;
using FeatherQR;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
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
            camera.backgroundColor = new Color32(0x14, 0x19, 0x25, 0xFF);
            camera.fieldOfView = 50;

            var light = new GameObject("Directional Light", typeof(Light)).GetComponent<Light>();
            light.type = LightType.Directional;
            light.transform.rotation = Quaternion.Euler(40, -30, 0);

            // The gallery's cards are uGUI, in a screen-space canvas with a raycaster for the buttons and the text field.
            // Pixel perfect, so a symbol drawn one texel a module lands on whole pixels.
            var canvas = AddCanvas("Canvas", sortingOrder: 0);
            canvas.pixelPerfect = true;
            canvas.gameObject.AddComponent<GraphicRaycaster>();
            // The main camera only clears the screen: the world exhibits are filmed by cameras of their own.
            camera.cullingMask = 0;

            // The exhibits, in card order. The Gallery moves each into its card.
            var first = AddRawImage(canvas.transform, "QR Code (RawImage)", "https://github.com/guitarrapc/FeatherQR", QRCodeView.SymbolType.StandardQR);
            AddExhibit(first, 0, Exhibit.Stage.Canvas, "uGUI RawImage",
                "The everyday square code: three finder patterns, 21 to 177 modules a side, up to 2,953 bytes.");

            // 2D: a sprite in the world. Each world exhibit sits far from the others, so its camera sees only it.
            var sprite = new GameObject("Micro QR (SpriteRenderer)", typeof(SpriteRenderer), typeof(QRCodeView));
            sprite.transform.position = new Vector3(0, -100, 0);
            Configure(sprite.GetComponent<QRCodeView>(), "SKU-0042-B", QRCodeView.SymbolType.MicroQR, pixelsPerModule: 1, ModuleStyle.Square, ("spriteWidth", 2f));
            AddExhibit(sprite.gameObject, 1, Exhibit.Stage.World, "SpriteRenderer",
                "One finder pattern, so it fits small parts. Holds up to 35 digits or 21 letters.", orthographic: true);

            var rmqr = AddRawImage(canvas.transform, "rMQR (RawImage)", "LOT 2026-12 / CABLE A17", QRCodeView.SymbolType.RmQR);
            AddExhibit(rmqr, 2, Exhibit.Stage.Canvas, "uGUI RawImage",
                "Rectangular Micro QR (ISO/IEC 23941), for long, narrow spaces such as labels and cable tags.");

            // Styled: circle modules in two brand colors. Circles need several pixels a module, so the texture is smoothed.
            var styled = AddRawImage(canvas.transform, "QR Code (styled)", "WIFI:T:WPA;S:FeatherQR Gallery;P:feather-2026;;", QRCodeView.SymbolType.StandardQR);
            Configure(styled, "WIFI:T:WPA;S:FeatherQR Gallery;P:feather-2026;;", QRCodeView.SymbolType.StandardQR, pixelsPerModule: 8, ModuleStyle.Circle,
                darkColor: new Color32(0x1F, 0x3A, 0x8A, 0xFF), lightColor: new Color32(0xF3, 0xF6, 0xFC, 0xFF));
            AddExhibit(styled, 3, Exhibit.Stage.Canvas, "Styled modules",
                "Circle modules in your colors. Phones offer to join this Wi-Fi. Finder patterns stay square.");

            // 3D: a texture on a quad that faces away from the camera a little, and swings further while Motion is on.
            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = "QR Code (Quad)";
            Object.DestroyImmediate(quad.GetComponent<Collider>());
            quad.GetComponent<MeshRenderer>().sharedMaterial = unlit;
            quad.transform.SetPositionAndRotation(new Vector3(100, -100, 0), Quaternion.Euler(8, 28, 0));
            quad.transform.localScale = Vector3.one * 3f;
            Configure(quad.AddComponent<QRCodeView>(), "こんにちは、Unity！日本語も読めます", QRCodeView.SymbolType.StandardQR, pixelsPerModule: 8, ModuleStyle.Square);
            AddSway(quad, period: 8f, new Vector3(4, 14, 0));
            AddExhibit(quad, 4, Exhibit.Stage.World, "3D textured quad",
                "Japanese text, on a quad in the 3D scene. It reads back at an angle.");

            // 3D: the module rectangles as blocks in front of a plate.
            // Turned toward the camera: seen far from the front, the block sides cover the light modules beside them.
            var symbol = new GameObject("QR Code (Blocks)", typeof(MeshFilter), typeof(MeshRenderer));
            symbol.GetComponent<MeshRenderer>().sharedMaterial = blocks;
            symbol.transform.SetPositionAndRotation(new Vector3(200, -100, 0), Quaternion.Euler(16, -20, 0));
            AddSway(symbol, period: 9.5f, new Vector3(6, 12, 0));
            var back = GameObject.CreatePrimitive(PrimitiveType.Quad);
            back.name = "Plate";
            Object.DestroyImmediate(back.GetComponent<Collider>());
            back.GetComponent<MeshRenderer>().sharedMaterial = plate;
            back.transform.SetParent(symbol.transform, false);
            var qrBlocks = symbol.AddComponent<QRCodeBlocks>();
            var serialized = new SerializedObject(qrBlocks);
            serialized.FindProperty("text").stringValue = "Every dark module is a block of one mesh";
            serialized.FindProperty("size").floatValue = 3f;
            serialized.FindProperty("depthInModules").floatValue = 0.6f;
            serialized.FindProperty("backPlate").objectReferenceValue = back.transform;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            qrBlocks.Refresh();
            AddExhibit(symbol, 5, Exhibit.Stage.World, "3D block mesh",
                "GetModuleRectangles() becomes one lit mesh, with depth, in front of a plate.");

            // UI Toolkit: an Image in a UIDocument, drawn above the cards and below the frames.
            var toolkit = new GameObject("QR Code (UI Toolkit)", typeof(UnityEngine.UIElements.UIDocument), typeof(QRCodeView));
            toolkit.GetComponent<UnityEngine.UIElements.UIDocument>().panelSettings = CreatePanelSettings("Gallery Panel", sortingOrder: 5);
            Configure(toolkit.GetComponent<QRCodeView>(), "geo:35.681236,139.767125", QRCodeView.SymbolType.StandardQR, pixelsPerModule: 1, ModuleStyle.Square);
            AddExhibit(toolkit, 6, Exhibit.Stage.Toolkit, "UI Toolkit Image",
                "The same Texture2D, in a UI Toolkit Image. It holds a geo: location, here Tokyo Station.");

            var editable = AddRawImage(canvas.transform, "QR Code (your text)", "Hello from FeatherQR", QRCodeView.SymbolType.StandardQR);
            AddExhibit(editable, 7, Exhibit.Stage.Canvas, "Your text",
                "Type, then press Enter or Make. The symbol is encoded on the spot.", editable: true);

            // Decoding: a camera picture that stays off until someone turns it on. The Gallery puts it in a panel of its own.
            var cameraPanel = new GameObject("Camera (RawImage)", typeof(RectTransform), typeof(RawImage), typeof(CameraReader));
            cameraPanel.transform.SetParent(canvas.transform, false);
            cameraPanel.SetActive(false);

            // The frames around the symbols found, on a canvas of their own above the rest, which the reader turns off while it captures.
            var overlayCanvas = AddCanvas("Overlay", sortingOrder: 10);
            var frames = new GameObject("Frames", typeof(RectTransform), typeof(SymbolOverlay));
            var framesRect = (RectTransform)frames.transform;
            framesRect.SetParent(overlayCanvas.transform, false);
            framesRect.anchorMin = Vector2.zero;
            framesRect.anchorMax = Vector2.one;
            framesRect.offsetMin = framesRect.offsetMax = Vector2.zero;

            // The screen reader, with an imported texture to read.
            var reader = new GameObject("Screen Reader", typeof(ScreenReader)).GetComponent<ScreenReader>();
            var readerProperties = new SerializedObject(reader);
            var textures = readerProperties.FindProperty("textures");
            textures.arraySize = 1;
            textures.GetArrayElementAtIndex(0).objectReferenceValue = CreateTextureAsset("Imported texture");
            readerProperties.FindProperty("cameraReader").objectReferenceValue = cameraPanel.GetComponent<CameraReader>();
            readerProperties.FindProperty("overlay").objectReferenceValue = frames.GetComponent<SymbolOverlay>();
            readerProperties.ApplyModifiedPropertiesWithoutUndo();

            // The header and the cards, built when the scene starts.
            var gallery = new GameObject("Gallery", typeof(Gallery)).GetComponent<Gallery>();
            var galleryProperties = new SerializedObject(gallery);
            galleryProperties.FindProperty("canvas").objectReferenceValue = canvas;
            galleryProperties.FindProperty("reader").objectReferenceValue = reader;
            galleryProperties.FindProperty("cameraReader").objectReferenceValue = cameraPanel.GetComponent<CameraReader>();
            galleryProperties.ApplyModifiedPropertiesWithoutUndo();

            // Clicks and typing reach uGUI through an event system, with the input module of the input handling the project uses.
#if ENABLE_INPUT_SYSTEM
            new GameObject("EventSystem", typeof(EventSystem), typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule));
#else
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
#endif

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

        private static Canvas AddCanvas(string name, int sortingOrder)
        {
            var canvas = new GameObject(name, typeof(Canvas), typeof(CanvasScaler)).GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            // Expand keeps the whole 1280x720 stage on screen at any aspect.
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            return canvas;
        }

        // The Gallery sizes and places the image in its card.
        private static QRCodeView AddRawImage(Transform canvas, string name, string text, QRCodeView.SymbolType type)
        {
            var image = new GameObject(name, typeof(RectTransform), typeof(RawImage), typeof(QRCodeView));
            image.transform.SetParent(canvas, false);
            image.GetComponent<RawImage>().raycastTarget = false;
            var view = image.GetComponent<QRCodeView>();
            Configure(view, text, type, pixelsPerModule: 1, ModuleStyle.Square);
            return view;
        }

        private static void AddExhibit(Component target, int order, Exhibit.Stage stage, string technique, string description, bool orthographic = false, bool editable = false)
            => AddExhibit(target.gameObject, order, stage, technique, description, orthographic, editable);

        private static void AddExhibit(GameObject target, int order, Exhibit.Stage stage, string technique, string description, bool orthographic = false, bool editable = false)
        {
            var exhibit = new SerializedObject(target.AddComponent<Exhibit>());
            exhibit.FindProperty("order").intValue = order;
            exhibit.FindProperty("stage").enumValueIndex = (int)stage;
            exhibit.FindProperty("technique").stringValue = technique;
            exhibit.FindProperty("description").stringValue = description;
            exhibit.FindProperty("orthographic").boolValue = orthographic;
            exhibit.FindProperty("editable").boolValue = editable;
            exhibit.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void AddSway(GameObject target, float period, Vector3 amplitude)
        {
            var sway = new SerializedObject(target.AddComponent<Sway>());
            sway.FindProperty("period").floatValue = period;
            sway.FindProperty("amplitude").vector3Value = amplitude;
            sway.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Configure(QRCodeView view, string text, QRCodeView.SymbolType type, int pixelsPerModule, ModuleStyle style, (string Name, float Value)? extra = null,
            Color32? darkColor = null, Color32? lightColor = null)
        {
            var serialized = new SerializedObject(view);
            serialized.FindProperty("text").stringValue = text;
            serialized.FindProperty("symbology").enumValueIndex = (int)type;
            serialized.FindProperty("pixelsPerModule").intValue = pixelsPerModule;
            serialized.FindProperty("moduleStyle").enumValueIndex = (int)style;
            if (extra is { } property)
                serialized.FindProperty(property.Name).floatValue = property.Value;
            if (darkColor is { } dark)
                serialized.FindProperty("darkColor").colorValue = dark;
            if (lightColor is { } light)
                serialized.FindProperty("lightColor").colorValue = light;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            view.Refresh();
        }

        // Scales with the screen as the uGUI canvas does, with Unity's default runtime theme.
        private static UnityEngine.UIElements.PanelSettings CreatePanelSettings(string name, int sortingOrder)
        {
            var themePath = $"{Folder}/{name} Theme.tss";
            File.WriteAllText(themePath, "@import url(\"unity-theme://default\");\n");
            AssetDatabase.ImportAsset(themePath);

            var settings = ScriptableObject.CreateInstance<UnityEngine.UIElements.PanelSettings>();
            settings.themeStyleSheet = AssetDatabase.LoadAssetAtPath<UnityEngine.UIElements.ThemeStyleSheet>(themePath);
            settings.scaleMode = UnityEngine.UIElements.PanelScaleMode.ScaleWithScreenSize;
            settings.referenceResolution = new Vector2Int(1280, 720);
            settings.screenMatchMode = UnityEngine.UIElements.PanelScreenMatchMode.MatchWidthOrHeight;
            settings.match = 0.5f;
            settings.sortingOrder = sortingOrder;
            var path = $"{Folder}/{name}.asset";
            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(settings, path);
            return settings;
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
