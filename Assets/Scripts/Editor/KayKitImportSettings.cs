#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace EmpiresRTS.Editor
{
    /// <summary>
    /// KayKit FBX import ayarlari — mobil icin optimize.
    /// </summary>
    public static class KayKitImportSettings
    {
        [MenuItem("EmpiresRTS/Setup KayKit Import Settings")]
        public static void ApplyImportSettings()
        {
            string[] guids = AssetDatabase.FindAssets("", new[] { "Assets/Resources/KayKit" });
            int count = 0;

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!path.EndsWith(".fbx")) continue;

                var importer = AssetImporter.GetAtPath(path) as ModelImporter;
                if (importer == null) continue;

                importer.globalScale = 1f;
                importer.materialImportMode = ModelImporterMaterialImportMode.None;
                importer.isReadable = false;
                importer.meshCompression = ModelImporterMeshCompression.Off;
                importer.SaveAndReimport();
                count++;
            }

            AssetDatabase.Refresh();
            Debug.Log($"KayKit: {count} FBX import ayari guncellendi.");
        }
    }
}
#endif
