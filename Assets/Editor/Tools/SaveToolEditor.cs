using UnityEditor;
using UnityEngine;

public static class SaveToolEditor
{
    [MenuItem("Tools/UnityFramework/Open Save Folder")]
    public static void OpenUserPath() => EditorUtility.RevealInFinder(Application.persistentDataPath);
}
