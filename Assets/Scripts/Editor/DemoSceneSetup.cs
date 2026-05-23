using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;

namespace EmpiresRTS.Editor
{
    public static class DemoSceneSetup
    {
        [MenuItem("EmpiresRTS/Setup Demo Scene")]
        public static void SetupDemoScene()
        {
            if (Object.FindObjectOfType<Core.GameBootstrap>() == null)
            {
                var bootstrap = new GameObject("GameBootstrap");
                bootstrap.AddComponent<Core.GameBootstrap>();
            }

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("EmpiresRTS v0.1: Demo hazir. Playground Play'e basin.");
        }

        [MenuItem("EmpiresRTS/Build Windows Demo")]
        public static void BuildWindowsDemo()
        {
            SetupDemoScene();

            var scenes = new[] { SceneManager.GetActiveScene().path };
            if (string.IsNullOrEmpty(scenes[0]))
            {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
                SetupDemoScene();
                var scenePath = "Assets/Scenes/Demo.unity";
                System.IO.Directory.CreateDirectory("Assets/Scenes");
                EditorSceneManager.SaveScene(scene, scenePath);
                scenes = new[] { scenePath };
            }

            var buildPath = "Builds/Windows/EmpiresRTS_v0.1.0.exe";
            System.IO.Directory.CreateDirectory("Builds/Windows");

            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = buildPath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.Development
            });

            if (report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
                Debug.Log($"Build basarili: {buildPath}");
            else
                Debug.LogError($"Build basarisiz: {report.summary.result}");
        }
    }
}
