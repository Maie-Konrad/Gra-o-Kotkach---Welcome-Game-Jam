using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

public class DialogueEditorWindow : EditorWindow
{
    private DialogueGraphView graphView;

    [MenuItem("Graph/Dialogue Graph")]
    public static void Open()
    {
        var window = GetWindow<DialogueEditorWindow>();
        window.titleContent = new GUIContent("Dialogue Graph");
         
        //GetWindow<DialogueEditorWindow>("Dialogue Editor");
    }
   
    private void OnEnable()
    {
        ConstructGraphView();
        GenrateToolbar();
    }
    private void ConstructGraphView()
    {
            graphView = new DialogueGraphView
            {

                name = "Dialogue Graph"
            };

            graphView.StretchToParentSize();
            rootVisualElement.Add(graphView);


    }
    private void GenrateToolbar()
    {
        var toolbar = new Toolbar();

        var nodeCreateButton  = new Button(() => {

            graphView.CreateNode("Dialogue Node");
        });

        nodeCreateButton.text = "Create Node";
        toolbar.Add(nodeCreateButton);
        rootVisualElement.Add(toolbar);

    }
    private void OnDisable()
    {
        rootVisualElement.Remove(graphView);
    }
}