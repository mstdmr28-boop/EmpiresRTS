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

        [MenuItem("EmpiresRTS/Build Android APK (Mobil)")]
        public static void BuildAndroidApk()
        {
            ConfigureAndroidSettings();
            BuildPlayer(BuildTarget.Android, "Builds/Android/EmpiresRTS_Mobile.apk");
        }

        [MenuItem("EmpiresRTS/Test Mobile UI in Editor")]
        public static void ToggleMobilePreview()
        {
            Core.PlatformHelper.ForceMobileInEditor = !Core.PlatformHelper.ForceMobileInEditor;
            Debug.Log($"Mobil onizleme: {(Core.PlatformHelper.ForceMobileInEditor ? "ACIK" : "KAPALI")} — Play'e basin.");
        }

        private static void ConfigureAndroidSettings()
        {
            PlayerSettings.companyName = "EmpiresRTS";
            PlayerSettings.productName = "EmpiresRTS";
            PlayerSettings.bundleVersion = "0.3.3";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, AndroidPackage);

            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
            PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)33;
            PlayerSettings.Android.bundleVersionCode = 4;

            PlayerSettings.Android.targetArchitectures =
                AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;

            PlayerSettings.SplashScreen.showUnityLogo = false;

            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;

            EditorUserBuildSettings.buildAppBundle = false;
            EditorUserBuildSettings.androidBuildSystem = AndroidBuildSystem.Gradle;

            AndroidIconGenerator.GenerateIcon();

            Debug.Log("Android v0.3.3 ayarlari tamam");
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
                Debug.Log($"Build basarili: {outputPath}");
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
