using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

public class DialogueGraphView : GraphView
{
    public readonly Vector2 DefaultNodeSize = new Vector2(200, 150);
    private readonly Vector2 entryPointSize = new Vector2(100, 150);

    public DialogueGraphView()
    {
        var styleSheet = Resources.Load<StyleSheet>("Dialogue");
        if (styleSheet != null) styleSheets.Add(styleSheet);

        style.flexGrow = 1;
        SetupZoom(ContentZoomer.DefaultMinScale, ContentZoomer.DefaultMaxScale);
        this.AddManipulator(new ContentDragger());
        this.AddManipulator(new SelectionDragger());
        this.AddManipulator(new RectangleSelector());

        var grid = new GridBackground();
        Insert(0, grid);
        grid.StretchToParentSize();
        AddElement(GenerateEntryPointNode());
    }

    public IEnumerable<DialogueNodeView> NodesForPersistence()
    {
        return nodes.ToList().OfType<DialogueNodeView>();
    }

    public override List<Port> GetCompatiblePorts(Port startPort, NodeAdapter nodeAdapter)
    {
        var compatiblePorts = new List<Port>();
        ports.ForEach(port =>
        {
            if (startPort != port && startPort.node != port.node &&
                startPort.direction != port.direction)
                compatiblePorts.Add(port);
        });
        return compatiblePorts;
    }

    private Port GeneratePort(DialogueNodeView node, Direction direction,
        Port.Capacity capacity = Port.Capacity.Single)
    {
        return node.InstantiatePort(Orientation.Horizontal, direction, capacity, typeof(float));
    }

    private DialogueNodeView GenerateEntryPointNode()
    {
        var node = new DialogueNodeView
        {
            title = "Start",
            GUID = Guid.NewGuid().ToString(),
            DialogueText = "EntryPoint",
            EntyPoint = true
        };

        var port = GeneratePort(node, Direction.Output);
        port.portName = "Next";
        node.outputContainer.Add(port);
        node.capabilities &= ~Capabilities.Movable;
        node.capabilities &= ~Capabilities.Deletable;
        node.RefreshExpandedState();
        node.RefreshPorts();
        node.SetPosition(new Rect(new Vector2(100, 200), entryPointSize));
        return node;
    }

    public DialogueNodeView CreateDialogueNode(string nodeName)
    {
        var node = new DialogueNodeView
        {
            title = nodeName,
            DialogueText = nodeName,
            GUID = Guid.NewGuid().ToString()
        };

        var inputPort = GeneratePort(node, Direction.Input, Port.Capacity.Multi);
        inputPort.portName = "Input";
        node.inputContainer.Add(inputPort);

        var textField = new TextField("Dialogue Text")
        {
            multiline = true
        };
        textField.SetValueWithoutNotify(node.DialogueText);
        textField.RegisterValueChangedCallback(evt =>
        {
            node.DialogueText = evt.newValue;
            node.title = string.IsNullOrWhiteSpace(evt.newValue) ? "Dialogue Node" : evt.newValue;
        });
        node.mainContainer.Add(textField);

        var button = new Button(() => AddChoicePort(node)) { text = "New Choice" };
        node.titleContainer.Add(button);

        node.RefreshExpandedState();
        node.RefreshPorts();
        node.SetPosition(new Rect(Vector2.zero, DefaultNodeSize));
        return node;
    }

    public void CreateNode(string nodeName)
    {
        AddElement(CreateDialogueNode(nodeName));
    }

    public void AddChoicePort(DialogueNodeView node, string requestedName = null)
    {
        var port = GeneratePort(node, Direction.Output);
        var count = node.outputContainer.Children().OfType<Port>().Count();
        port.portName = string.IsNullOrWhiteSpace(requestedName) ? $"Choice {count}" : requestedName;

        var labelField = new TextField { value = port.portName };
        labelField.RegisterValueChangedCallback(evt => port.portName = evt.newValue);
        port.contentContainer.Add(labelField);

        var removeButton = new Button(() => RemoveChoicePort(node, port)) { text = "X" };
        port.contentContainer.Add(removeButton);
        node.outputContainer.Add(port);
        node.RefreshExpandedState();
        node.RefreshPorts();
    }

    private void RemoveChoicePort(DialogueNodeView node, Port port)
    {
        foreach (var edge in port.connections.ToList())
        {
            edge.input?.Disconnect(edge);
            edge.output?.Disconnect(edge);
            RemoveElement(edge);
        }
        node.outputContainer.Remove(port);
        node.RefreshExpandedState();
        node.RefreshPorts();
    }

    public void ClearForLoad()
    {
        foreach (var edge in edges.ToList()) RemoveElement(edge);
        foreach (var node in NodesForPersistence().Where(node => !node.EntyPoint).ToList())
            RemoveElement(node);
    }

    public void ConnectNodes(DialogueNodeView source, DialogueNodeView target, int choiceIndex = 0)
    {
        var outputPorts = source.outputContainer.Children().OfType<Port>().ToList();
        var inputPort = target.inputContainer.Children().OfType<Port>().FirstOrDefault();
        if (choiceIndex < 0 || choiceIndex >= outputPorts.Count || inputPort == null) return;

        var edge = new Edge { output = outputPorts[choiceIndex], input = inputPort };
        edge.output.Connect(edge);
        edge.input.Connect(edge);
        AddElement(edge);
    }
}


