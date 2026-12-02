using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

public class DialogueEditorWindow : EditorWindow
{
    private DialogueGraphView graphView;
    private DropdownField graphPicker;
    private string currentGraphName;
    private bool isRefreshingPicker;

    [MenuItem("Graph/Dialogue Graph")]
    public static void Open()
    {
        var window = GetWindow<DialogueEditorWindow>();
        window.titleContent = new GUIContent("Dialogue Graph");
    }

    private void OnEnable()
    {
        rootVisualElement.Clear();
        BuildGraphView();
        BuildToolbar();
        RefreshGraphList(true);
    }

    private void BuildGraphView()
    {
        graphView = new DialogueGraphView { name = "Dialogue Graph" };
        graphView.StretchToParentSize();
        rootVisualElement.Add(graphView);
    }

    private void BuildToolbar()
    {
        var toolbar = new Toolbar();

        graphPicker = new DropdownField(string.Empty, new List<string>(), 0);
        graphPicker.style.minWidth = 180;
        graphPicker.RegisterValueChangedCallback(evt =>
        {
            if (!isRefreshingPicker && !string.IsNullOrEmpty(evt.newValue))
                LoadGraph(evt.newValue);
        });
        toolbar.Add(graphPicker);

        toolbar.Add(new Button(CreateNewGraph) { text = "New Dialogue Graph" });
        toolbar.Add(new Button(SaveCurrentGraph) { text = "Save" });
        toolbar.Add(new Button(() => graphView.CreateNode("Dialogue Node")) { text = "Create Node" });

        rootVisualElement.Add(toolbar);
    }

    private void RefreshGraphList(bool loadSelection, string preferredName = null)
    {
        var names = DialogueGraphSaveUtility.GetAvailableDialogueNames();
        isRefreshingPicker = true;
        graphPicker.choices = names;
        graphPicker.SetEnabled(names.Count > 0);

        if (names.Count > 0)
        {
            var selection = !string.IsNullOrEmpty(preferredName) && names.Contains(preferredName)
                ? preferredName
                : !string.IsNullOrEmpty(currentGraphName) && names.Contains(currentGraphName)
                    ? currentGraphName
                    : names[0];

            graphPicker.SetValueWithoutNotify(selection);
            currentGraphName = selection;
        }
        else
        {
            graphPicker.SetValueWithoutNotify("No saved graphs");
            currentGraphName = null;
        }
        isRefreshingPicker = false;

        if (loadSelection && !string.IsNullOrEmpty(currentGraphName))
            LoadGraph(currentGraphName);
    }

    private void LoadGraph(string graphName)
    {
        if (DialogueGraphSaveUtility.Load(graphView, graphName))
        {
            currentGraphName = graphName;
            isRefreshingPicker = true;
            graphPicker.SetValueWithoutNotify(graphName);
            isRefreshingPicker = false;
        }
        else
        {
            EditorUtility.DisplayDialog("Dialogue graph not found",
                $"Could not load '{graphName}' from Resources/Dialogues.", "OK");
            RefreshGraphList(true);
        }
    }

    private void SaveCurrentGraph()
    {
        if (string.IsNullOrEmpty(currentGraphName))
        {
            EditorUtility.DisplayDialog("No graph selected",
                "Create a new dialogue graph before saving.", "OK");
            return;
        }

        DialogueGraphSaveUtility.Save(graphView, currentGraphName);
        RefreshGraphList(false, currentGraphName);
    }

    private void CreateNewGraph()
    {
        DialogueGraphNamePrompt.Open(CreateGraph);
    }

    private void CreateGraph(string graphName)
    {
        var safeName = graphName.Trim();
        if (string.IsNullOrEmpty(safeName))
            return;

        if (DialogueGraphSaveUtility.GetAvailableDialogueNames().Contains(safeName))
        {
            EditorUtility.DisplayDialog("Name already exists",
                $"A dialogue graph named '{safeName}' already exists. Choose a different name.", "OK");
            return;
        }

        graphView.ClearForLoad();
        currentGraphName = safeName;
        DialogueGraphSaveUtility.Save(graphView, currentGraphName);
        RefreshGraphList(false, currentGraphName);
    }

    private void OnDisable()
    {
        if (graphView != null)
            rootVisualElement.Remove(graphView);
    }
}
