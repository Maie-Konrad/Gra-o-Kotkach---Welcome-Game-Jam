using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class DialogueRunner : MonoBehaviour
{
    private const int MaxChoices = 4;

    [SerializeField] private DialogueAsset dialogue;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private Button[] choiceButtons = new Button[MaxChoices];
    [SerializeField] private GameObject dialogueRoot;
    [SerializeField] private UnityEvent onDialogueEnded;

    private readonly UnityAction[] activeChoiceCallbacks = new UnityAction[MaxChoices];
    private string currentNodeId;

    private void Start()
    {
        StartDialogue();
    }

    public void StartDialogue()
    {
        HideChoiceButtons();

        if (!ValidateUiReferences())
        {
            EndDialogue();
            return;
        }

        if (dialogue == null)
        {
            Debug.LogError("DialogueRunner: assign a DialogueAsset before starting the dialogue.", this);
            EndDialogue();
            return;
        }

        if (string.IsNullOrWhiteSpace(dialogue.startNodeId))
        {
            Debug.LogError("DialogueRunner: the DialogueAsset has no startNodeId.", dialogue);
            EndDialogue();
            return;
        }

        if (dialogueRoot != null)
            dialogueRoot.SetActive(true);

        ShowNode(dialogue.startNodeId);
    }

    public void ShowNode(string nodeId)
    {
        HideChoiceButtons();

        if (dialogue == null)
        {
            Debug.LogError("DialogueRunner: cannot show a node because no DialogueAsset is assigned.", this);
            EndDialogue();
            return;
        }

        if (dialogueText == null)
        {
            Debug.LogError("DialogueRunner: assign a TextMeshProUGUI component for the node text.", this);
            EndDialogue();
            return;
        }

        if (string.IsNullOrWhiteSpace(nodeId))
        {
            Debug.LogError("DialogueRunner: the requested node ID is empty.", dialogue);
            EndDialogue();
            return;
        }

        DialogueNodeData node = FindNodeSafely(nodeId);
        if (node == null)
        {
            Debug.LogError(string.Format("DialogueRunner: node '{0}' was not found in asset '{1}'.", nodeId, dialogue.name), dialogue);
            EndDialogue();
            return;
        }

        currentNodeId = node.nodeId;
        dialogueText.text = node.text ?? string.Empty;

        int validChoiceCount = 0;
        int shownChoiceCount = 0;

        if (node.choices != null)
        {
            foreach (DialogueChoiceData choice in node.choices)
            {
                if (choice == null || string.IsNullOrWhiteSpace(choice.targetNodeId))
                {
                    Debug.LogWarning(string.Format("DialogueRunner: a choice on node '{0}' has no targetNodeId and was skipped.", node.nodeId), dialogue);
                    continue;
                }

                if (FindNodeSafely(choice.targetNodeId) == null)
                {
                    Debug.LogWarning(string.Format("DialogueRunner: choice '{0}' on node '{1}' targets missing node '{2}' and was skipped.",
                        choice.label, node.nodeId, choice.targetNodeId), dialogue);
                    continue;
                }

                validChoiceCount++;

                if (shownChoiceCount >= MaxChoices)
                    continue;

                Button button = choiceButtons[shownChoiceCount];
                TextMeshProUGUI buttonText = button != null ? button.GetComponentInChildren<TextMeshProUGUI>(true) : null;

                if (button == null || buttonText == null)
                {
                    Debug.LogError(string.Format("DialogueRunner: choice button slot {0} is missing a Button or TextMeshProUGUI child.", shownChoiceCount + 1), this);
                    continue;
                }

                buttonText.text = string.IsNullOrWhiteSpace(choice.label)
                    ? button.gameObject.name
                    : choice.label;

                string targetNodeId = choice.targetNodeId;
                UnityAction callback = delegate { ShowNode(targetNodeId); };
                activeChoiceCallbacks[shownChoiceCount] = callback;
                button.onClick.AddListener(callback);
                button.gameObject.SetActive(true);
                shownChoiceCount++;
            }
        }

        if (validChoiceCount > MaxChoices)
        {
            Debug.LogWarning(string.Format("DialogueRunner: node '{0}' has {1} valid choices; only the first {2} are shown.",
                node.nodeId, validChoiceCount, MaxChoices), dialogue);
        }

        if (shownChoiceCount == 0)
            EndDialogue();
    }

    private bool ValidateUiReferences()
    {
        if (dialogueText == null)
        {
            Debug.LogError("DialogueRunner: assign a TextMeshProUGUI component for the node text.", this);
            return false;
        }

        if (choiceButtons == null || choiceButtons.Length < MaxChoices)
        {
            Debug.LogError(string.Format("DialogueRunner: assign exactly {0} fixed choice buttons.", MaxChoices), this);
            return false;
        }

        for (int i = 0; i < MaxChoices; i++)
        {
            if (choiceButtons[i] == null)
            {
                Debug.LogError(string.Format("DialogueRunner: choice button slot {0} is not assigned.", i + 1), this);
                return false;
            }

            if (choiceButtons[i].GetComponentInChildren<TextMeshProUGUI>(true) == null)
            {
                Debug.LogError(string.Format("DialogueRunner: choice button '{0}' has no TextMeshProUGUI child.", choiceButtons[i].name), choiceButtons[i]);
                return false;
            }
        }

        return true;
    }

    private DialogueNodeData FindNodeSafely(string nodeId)
    {
        if (dialogue == null || dialogue.nodes == null || string.IsNullOrWhiteSpace(nodeId))
            return null;

        for (int i = 0; i < dialogue.nodes.Count; i++)
        {
            DialogueNodeData node = dialogue.nodes[i];
            if (node != null && node.nodeId == nodeId)
                return node;
        }

        return null;
    }

    private void HideChoiceButtons()
    {
        if (choiceButtons == null)
            return;

        int buttonCount = Mathf.Min(choiceButtons.Length, MaxChoices);
        for (int i = 0; i < buttonCount; i++)
        {
            Button button = choiceButtons[i];
            if (button != null)
            {
                if (activeChoiceCallbacks[i] != null)
                    button.onClick.RemoveListener(activeChoiceCallbacks[i]);

                button.gameObject.SetActive(false);
            }

            activeChoiceCallbacks[i] = null;
        }
    }

    private void EndDialogue()
    {
        currentNodeId = null;
        HideChoiceButtons();

        if (dialogueRoot != null)
            dialogueRoot.SetActive(false);

        onDialogueEnded?.Invoke();
    }
}