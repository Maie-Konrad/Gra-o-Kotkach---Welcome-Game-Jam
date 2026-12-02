using System;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

public class DialogueGraphView : GraphView
{
    private readonly Vector2 defualtNodeSize = new Vector2(150, 200);
    public DialogueGraphView()
    {


        styleSheets.Add(Resources.Load<StyleSheet>("Dialogue"));

        style.flexGrow = 1;

        SetupZoom(
            ContentZoomer.DefaultMinScale,
            ContentZoomer.DefaultMaxScale
        );

        this.AddManipulator(new ContentDragger());
        this.AddManipulator(new SelectionDragger());
        this.AddManipulator(new RectangleSelector());


        var grid = new GridBackground();
        Insert(0, grid );
        grid.StretchToParentSize();


        AddElement(GenerateEntryPointNode());

    }
    public override List<Port> GetCompatiblePorts(Port startPort, NodeAdapter nodeAdapter)
    {
        var compatiblePorts = new List<Port>();
        ports.ForEach((port) =>
        {
            if (startPort != port && startPort.node != port.node)
            {
                compatiblePorts.Add(port);

            }
        });

        return compatiblePorts;
    }
  private Port GeneratePort(DialogueNodeView node, Direction portDirection, Port.Capacity capacity = Port.Capacity.Single)
    {
        return node.InstantiatePort(Orientation.Horizontal, portDirection, capacity, typeof(float));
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

         var generatedPort = GeneratePort(node, Direction.Output);
        generatedPort.portName = "Next";
        node.outputContainer.Add(generatedPort);

        node.RefreshExpandedState();
        node.RefreshPorts();

        node.SetPosition(
            new Rect(100, 200 ,100, 150) 
        );

        return node;
    }

    public DialogueNodeView CreateDialogueNode(string nodeName)
    {

        var dialogueNode = new DialogueNodeView
        {
            title = nodeName,
            DialogueText = nodeName,
            GUID = Guid.NewGuid().ToString()
        

        };
        var inputPort = GeneratePort(dialogueNode, Direction.Input, Port.Capacity.Multi);

        inputPort.portName = "Input";
        dialogueNode.inputContainer.Add(inputPort);

        var button = new Button(() => { AddChoicePort(dialogueNode); });
        dialogueNode.titleContainer.Add(button);
        button.text = "New Choice";


        dialogueNode.RefreshExpandedState();
        dialogueNode.RefreshPorts();
        dialogueNode.SetPosition(new Rect(Vector2.zero, defualtNodeSize));

        return dialogueNode;
    }
    public void CreateNode(string nodeName)
    {
      
        AddElement(CreateDialogueNode(nodeName));
    }

    private void AddChoicePort(DialogueNodeView dialgueNode)
    {
        var generatedPort = GeneratePort(dialgueNode, Direction.Output);

        var outputPortCount = dialgueNode.outputContainer.Query("connector").ToList().Count;
        generatedPort.portName = $"CHoice{outputPortCount}";

        dialgueNode.outputContainer.Add(generatedPort);
        dialgueNode.RefreshExpandedState();
        dialgueNode.RefreshPorts() ;


    }
}