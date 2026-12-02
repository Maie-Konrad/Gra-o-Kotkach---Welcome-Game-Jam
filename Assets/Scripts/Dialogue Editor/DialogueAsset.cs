using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class DialogueChoiceData
{
    public string label;
    public string targetNodeId;
}

[Serializable]
public class DialogueNodeData
{
    public string nodeId;
    [TextArea(2, 6)] public string text;
    public Vector2 editorPosition;
    public List<DialogueChoiceData> choices = new List<DialogueChoiceData>();
}

[CreateAssetMenu(fileName = "Dialogue", menuName = "Dialogue/Dialogue Asset")]
public class DialogueAsset : ScriptableObject
{
    public string startNodeId;
    public List<DialogueNodeData> nodes = new List<DialogueNodeData>();

    public DialogueNodeData FindNode(string nodeId)
    {
        return nodes.Find(node => node.nodeId == nodeId);
    }
}
