#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;

namespace EmpiresRTS.Editor
{
    public static class DemoSceneSetup
    {
        private const string DemoScenePath = "Assets/Scenes/Demo.unity";
        private const string AndroidPackage = "com.empiresrts.game";

        [MenuItem("EmpiresRTS/Setup Demo Scene")]
        public static void SetupDemoScene()
        {
            if (Object.FindObjectOfType<Core.GameBootstrap>() == null)
            {
                var bootstrap = new GameObject("GameBootstrap");
                bootstrap.AddComponent<Core.GameBootstrap>();
            }

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("EmpiresRTS: Demo hazir. Play'e basin.");
        }

        [MenuItem("EmpiresRTS/Build Windows Demo")]
        public static void BuildWindowsDemo()
        {
            BuildPlayer(BuildTarget.StandaloneWindows64, "Builds/Windows/EmpiresRTS_Windows.exe");
        }

        // Kisa yol: Gradle Windows'ta uzun yolda "compression failed" verebiliyor
        private const string AndroidApkShortPath = "C:/EmpiresBuild/EmpiresRTS_v0.9.1_arm64.apk";
        private const string AndroidApkProjectPath = "Builds/Android/EmpiresRTS_v0.9.1_arm64.apk";

        [MenuItem("EmpiresRTS/Build Android APK (Mobil)")]
        public static void BuildAndroidApk()
        {
            ConfigureAndroidSettings();
            BuildPlayer(BuildTarget.Android, AndroidApkShortPath);
        }

        [MenuItem("EmpiresRTS/Test Mobile UI in Editor")]
        public static void ToggleMobilePreview()
        {
            Core.PlatformHelper.ForceMobileInEditor = !Core.PlatformHelper.ForceMobileInEditor;
            Debug.Log($"Mobil onizleme: {(Core.PlatformHelper.ForceMobileInEditor ? "ACIK" : "KAPALI")} — Play'e basin.");
        }

        private static void CopyApkToProjectBuilds(string builtApkPath)
        {
            try
            {
                var projectRoot = System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath, ".."));
                var dest = System.IO.Path.Combine(projectRoot, AndroidApkProjectPath);
                System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(dest));
                System.IO.File.Copy(builtApkPath, dest, true);
                Debug.Log($"APK kopyalandi: {dest}");
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning($"APK proje klasorune kopyalanamadi: {ex.Message}");
            }
        }

        private static void ConfigureAndroidSettings()
        {
            System.IO.Directory.CreateDirectory("C:/EmpiresBuild");
            System.Environment.SetEnvironmentVariable("GRADLE_USER_HOME", "C:/EmpiresBuild/gradle");
            System.Environment.SetEnvironmentVariable("TMP", "C:/EmpiresBuild/tmp");
            System.Environment.SetEnvironmentVariable("TEMP", "C:/EmpiresBuild/tmp");
            System.IO.Directory.CreateDirectory("C:/EmpiresBuild/tmp");
            System.IO.Directory.CreateDirectory("C:/EmpiresBuild/gradle");

            PlayerSettings.companyName = "EmpiresRTS";
            PlayerSettings.productName = "EmpiresRTS";
            PlayerSettings.bundleVersion = "0.9.1";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, AndroidPackage);

            // IL2CPP + ARM64 = modern Android (14/15) zorunlu
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
            PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)33;
            PlayerSettings.Android.bundleVersionCode = 23;

            PlayerSettings.SplashScreen.showUnityLogo = false;

            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;

            EditorUserBuildSettings.buildAppBundle = false;
            EditorUserBuildSettings.androidBuildSystem = AndroidBuildSystem.Gradle;

            AndroidIconGenerator.GenerateIcon();
            KayKitImportSettings.ApplyImportSettings();
            EnsureMobileShadersIncluded();

            Debug.Log("Android v0.9.1: Zoom duzeltme, gercekci dag sirasi, maden gorselleri");
        }

        private static void EnsureMobileShadersIncluded()
        {
            string[] shaderNames =
            {
                "Unlit/Transparent",
                "Legacy Shaders/Transparent/Diffuse",
            };

            var graphicsSettings = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset");
            if (graphicsSettings == null || graphicsSettings.Length == 0) return;

            var so = new SerializedObject(graphicsSettings[0]);
            var array = so.FindProperty("m_AlwaysIncludedShaders");
            if (array == null) return;

            foreach (var name in shaderNames)
            {
                var shader = Shader.Find(name);
                if (shader == null) continue;

                bool exists = false;
                for (int i = 0; i < array.arraySize; i++)
                {
                    if (array.GetArrayElementAtIndex(i).objectReferenceValue == shader)
                    {
                        exists = true;
                        break;
                    }
                }

                if (!exists)
                {
                    array.InsertArrayElementAtIndex(array.arraySize);
                    array.GetArrayElementAtIndex(array.arraySize - 1).objectReferenceValue = shader;
                }
            }

            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void BuildPlayer(BuildTarget target, string outputPath)
        {
            EnsureDemoSceneSaved();
            ConfigureAndroidSettingsIfNeeded(target);

            var scenes = new[] { DemoScenePath };
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(DemoScenePath, true) };

            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(outputPath));

            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = outputPath,
                target = target,
                options = BuildOptions.None
            });

            if (report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
            {
                CopyApkToProjectBuilds(outputPath);
                Debug.Log($"Build basarili: {outputPath}");
            }
            else
                Debug.LogError($"Build basarisiz: {report.summary.result}");
        }

        private static void ConfigureAndroidSettingsIfNeeded(BuildTarget target)
        {
            if (target == BuildTarget.Android)
                ConfigureAndroidSettings();
        }

        private static string EnsureDemoSceneSaved()
        {
            var scene = EditorSceneManager.OpenScene(DemoScenePath, OpenSceneMode.Single);

            // Sahnedeki fazla objeleri temizle - bootstrap runtime olusturur
            foreach (var cam in Object.FindObjectsOfType<UnityEngine.Camera>())
                Object.DestroyImmediate(cam.gameObject);
            foreach (var light in Object.FindObjectsOfType<Light>())
                Object.DestroyImmediate(light.gameObject);

            var existing = Object.FindObjectOfType<Core.GameBootstrap>();
            if (existing == null)
            {
                var bootstrap = new GameObject("GameBootstrap");
                bootstrap.AddComponent<Core.GameBootstrap>();
            }

            EditorSceneManager.SaveScene(scene, DemoScenePath);
            return DemoScenePath;
        }
    }
}
#endif
