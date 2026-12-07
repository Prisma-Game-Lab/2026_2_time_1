using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Garante que o registro esta atualizado em todo Build e traz alguns atalhos de desenvolvimento.
public class SaveRegistryBuildHook : IPreprocessBuildWithReport
{
    public int callbackOrder => 0;

    public void OnPreprocessBuild(BuildReport report)
    {
        SaveRegistry.Instance.Refresh();
    }

    [MenuItem("Tools/Save/Refresh Registry")]
    private static void RefreshRegistry()
    {
        SaveRegistry.Instance.Refresh();
    }

    [MenuItem("Tools/Save/Open Save Folder")]
    private static void OpenSaveFolder()
    {
        EditorUtility.RevealInFinder(Application.persistentDataPath);
    }

    [MenuItem("Tools/Save/Delete Save File")]
    private static void DeleteSaveFile()
    {
        string path = SaveSystem.FilePath;
        foreach (string file in new[] { path, path + ".bak", path + ".tmp" })
        {
            if (File.Exists(file))
                File.Delete(file);
        }
        Debug.Log("[SaveSystem] Save apagado.");
    }
}
