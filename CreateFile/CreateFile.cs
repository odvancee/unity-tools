// MIT No Attribution License - odvancee
// Source: https://github.com/odvancee/unity-tools

#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

#if UNITY_6000_4_OR_NEWER
using AssetCreationAction = UnityEditor.ProjectWindowCallback.AssetCreationEndAction;
using ObjectId = UnityEngine.EntityId;
#else
using AssetCreationAction = UnityEditor.ProjectWindowCallback.EndNameEditAction;
using ObjectId = System.Int32;
#endif

public static class CreateFile
{
    [MenuItem("Assets/Create/File/Markdown", priority = 11)]
    private static void CreateMarkdown()
    {
        Create("NewMarkdownFile.md", string.Empty);
    }

    [MenuItem("Assets/Create/File/Txt", priority = 12)]
    private static void CreateTxt()
    {
        Create("NewTextFile.txt", string.Empty);
    }

    [MenuItem("Assets/Create/File/Json", priority = 13)]
    private static void CreateJson()
    {
        Create("NewJsonFile.json", string.Empty);
    }

    private static void Create(string fileName, string content)
    {
        string folderPath = GetSelectedPath();
        string filePath = Path.Combine(folderPath, fileName);

        CreateFileAction action = ScriptableObject.CreateInstance<CreateFileAction>();
        action.Content = content;

        ProjectWindowUtil.StartNameEditingIfProjectWindowExists(
            default(ObjectId), action, filePath, null, null);
    }

    private static string GetSelectedPath()
    {
        Object selectedObject = Selection.activeObject;

        if (selectedObject == null) return "Assets";

        string path = AssetDatabase.GetAssetPath(selectedObject);

        if (string.IsNullOrEmpty(path)) return "Assets";

        if (AssetDatabase.IsValidFolder(path)) return path;

        return Path.GetDirectoryName(path);
    }

    private sealed class CreateFileAction : AssetCreationAction
    {
        public string Content;

        public override void Action(ObjectId objectId, string pathName, string resourceFile)
        {
            File.WriteAllText(pathName, Content);
            AssetDatabase.ImportAsset(pathName);
            Object createdAsset = AssetDatabase.LoadAssetAtPath<Object>(pathName);
            ProjectWindowUtil.ShowCreatedAsset(createdAsset);
        }
    }
}
#endif
