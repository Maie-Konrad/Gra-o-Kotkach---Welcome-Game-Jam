using System;
using UnityEditor;
using UnityEngine;

public class DialogueGraphNamePrompt : EditorWindow
{
    private string graphName = "New Dialogue Graph";
    private Action<string> onCreate;

    public static void Open(Action<string> onCreate)
    {
        var window = CreateInstance<DialogueGraphNamePrompt>();
        window.titleContent = new GUIContent("New Dialogue Graph");
        window.onCreate = onCreate;
        window.minSize = new Vector2(360, 110);
        window.maxSize = new Vector2(520, 110);
        window.ShowUtility();
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("Enter a name for the new dialogue graph:");
        GUI.SetNextControlName("GraphName");
        graphName = EditorGUILayout.TextField("Name", graphName);

        GUILayout.FlexibleSpace();
        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("Create"))
            {
                if (!string.IsNullOrWhiteSpace(graphName))
                {
                    onCreate?.Invoke(graphName.Trim());
                    Close();
                }
            }

            if (GUILayout.Button("Cancel"))
                Close();
        }

        if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Return)
        {
            if (!string.IsNullOrWhiteSpace(graphName))
            {
                onCreate?.Invoke(graphName.Trim());
                Close();
                Event.current.Use();
            }
        }
    }
}
