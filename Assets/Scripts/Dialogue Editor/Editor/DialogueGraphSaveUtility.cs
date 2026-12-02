using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEditor.Experimental.GraphView;

public static class DialogueGraphSaveUtility
{
    private const string DialogueFolder = "Assets/Resources/Dialogues";

    public static void Save(DialogueGraphView graph, string assetName)
    {
        if (graph == null || string.IsNullOrWhiteSpace(assetName)) return;
        EnsureFolder();
        var assetPath = $"{DialogueFolder}/{Sanitize(assetName)}.asset";
        var asset = AssetDatabase.LoadAssetAtPath<DialogueAsset>(assetPath);
        if (asset == null)
        {
            asset = ScriptableObject.CreateInstance<DialogueAsset>();
            AssetDatabase.CreateAsset(asset, assetPath);
        }

        var nodes = graph.nodes.ToList().OfType<DialogueNodeView>().ToList();
        var start = nodes.FirstOrDefault(node => node.EntyPoint);
        asset.nodes.Clear();
        asset.startNodeId = null;

        foreach (var node in nodes.Where(node => !node.EntyPoint))
        {
            var data = new DialogueNodeData
            {
                nodeId = node.GUID,
                text = node.DialogueText,
                editorPosition = node.GetPosition().position
            };

            foreach (var port in node.outputContainer.Children().OfType<Port>())
            {
                var edge = port.connections.FirstOrDefault();
                var target = edge?.input?.node as DialogueNodeView;
                data.choices.Add(new DialogueChoiceData
                {
                    label = port.portName,
                    targetNodeId = target != null ? target.GUID : null
                });
            }

            asset.nodes.Add(data);
        }

        if (start != null)
        {
            var startEdge = start.outputContainer.Children().OfType<Port>()
                .SelectMany(port => port.connections)
                .FirstOrDefault();
            asset.startNodeId = (startEdge?.input?.node as DialogueNodeView)?.GUID;
        }

        EditorUtility.SetDirty(asset);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    public static List<string> GetAvailableDialogueNames()
    {
        if (!AssetDatabase.IsValidFolder(DialogueFolder))
            return new List<string>();

        return AssetDatabase.FindAssets("t:DialogueAsset", new[] { DialogueFolder })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Select(path => System.IO.Path.GetFileNameWithoutExtension(path))
            .OrderBy(name => name)
            .ToList();
    }
    public static bool Load(DialogueGraphView graph, string assetName)
    {
        if (graph == null || string.IsNullOrWhiteSpace(assetName)) return false;
        var asset = Resources.Load<DialogueAsset>($"Dialogues/{Sanitize(assetName)}");
        if (asset == null) return false;

        graph.ClearForLoad();
        var byId = new Dictionary<string, DialogueNodeView>();
        foreach (var data in asset.nodes)
        {
            var node = graph.CreateDialogueNode(data.text);
            node.GUID = data.nodeId;
            node.DialogueText = data.text;
            node.SetPosition(new Rect(data.editorPosition, graph.DefaultNodeSize));
            graph.AddElement(node);
            byId[data.nodeId] = node;

            foreach (var choice in data.choices)
                graph.AddChoicePort(node, choice.label);
        }

        var start = graph.NodesForPersistence().FirstOrDefault(node => node.EntyPoint);
        if (start != null)
        {
            var target = byId.Values.FirstOrDefault(node => node.GUID == asset.startNodeId);
            if (target != null) graph.ConnectNodes(start, target);
        }

        foreach (var data in asset.nodes)
        {
            if (!byId.TryGetValue(data.nodeId, out var source)) continue;
            for (var i = 0; i < data.choices.Count; i++)
            {
                var choice = data.choices[i];
                if (string.IsNullOrEmpty(choice.targetNodeId) ||
                    !byId.TryGetValue(choice.targetNodeId, out var target)) continue;
                graph.ConnectNodes(source, target, i);
            }
        }

        return true;
    }

    private static void EnsureFolder()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            AssetDatabase.CreateFolder("Assets", "Resources");
        if (!AssetDatabase.IsValidFolder(DialogueFolder))
            AssetDatabase.CreateFolder("Assets/Resources", "Dialogues");
    }

    private static string Sanitize(string value)
    {
        foreach (var invalid in System.IO.Path.GetInvalidFileNameChars())
            value = value.Replace(invalid, '_');
        return value.Trim();
    }
}

