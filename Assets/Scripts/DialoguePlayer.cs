using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class DialoguePlayer : MonoBehaviour
{
    [Header("Assign the UIDocument that has your styled dialogue panel")]
    public UIDocument uiDocument;

    private Label dialogueLabel;
    private VisualElement dialoguePanel;
    private Coroutine typingRoutine;
    private bool isTyping = false;
    private string currentFullText;

    void Awake()
    {
        if (uiDocument == null)
        {
            Debug.LogError("DialoguePlayer: UIDocument is not assigned!");
            return;
        }

        var root = uiDocument.rootVisualElement;
        dialogueLabel = root.Q<Label>("dialogueText");
        dialoguePanel = root.Q<VisualElement>("dialoguePanel");

        if (dialogueLabel == null)
            Debug.LogError("DialoguePlayer: Could not find a Label named 'dialogueText' in the UXML!");
        if (dialoguePanel == null)
            Debug.LogError("DialoguePlayer: Could not find a VisualElement named 'dialoguePanel' in the UXML!");

        // Hide panel at start
        if (dialoguePanel != null)
            dialoguePanel.style.display = DisplayStyle.None;
    }


    public void PlayLine(string text, float typingSpeed)
    {
        if (dialogueLabel == null) return;

        // Ensure dialogue box is visible when there is text
        if (!string.IsNullOrEmpty(text))
            dialoguePanel.style.display = DisplayStyle.Flex;

        if (typingRoutine != null)
            StopCoroutine(typingRoutine);

        currentFullText = text;
        typingRoutine = StartCoroutine(TypeText(text, typingSpeed));
    }

    private IEnumerator TypeText(string fullText, float delay)
    {
        isTyping = true;
        dialogueLabel.text = "";

        // Split on spaces to get words
        string[] words = fullText.Split(' ');

        // Reveal from rightmost word to leftmost
        for (int i = words.Length - 1; i >= 0; i--)
        {
            // Prepend the next word to the label
            if (dialogueLabel.text == "")
                dialogueLabel.text = words[i];
            else
                dialogueLabel.text = words[i] + " " + dialogueLabel.text;

            yield return new WaitForSeconds(delay);
        }

        isTyping = false;
        typingRoutine = null;
    }


    // Called by CutsceneController before advancing
    public bool TryCompleteLine()
    {
        if (isTyping)
        {
            StopCoroutine(typingRoutine);
            dialogueLabel.text = currentFullText;
            isTyping = false;
            typingRoutine = null;
            return true; // consumed click
        }
        return false; // not typing, let controller advance
    }

    public void ShowDialogueBox()
    {
        if (dialoguePanel != null)
        {
            dialoguePanel.style.display = DisplayStyle.Flex;
            dialoguePanel.style.opacity = 1f; // triggers fade-in
        }
    }

    public void HideDialogueBox()
    {
        if (dialoguePanel != null)
        {
            dialoguePanel.style.opacity = 0f; // triggers fade-out
                                              // optional: delay hiding completely until fade finishes
            uiDocument.StartCoroutine(HideAfterFade());
        }
    }

    private IEnumerator HideAfterFade()
    {
        yield return new WaitForSeconds(0.8f); // match transition-duration
        dialoguePanel.style.display = DisplayStyle.None;
    }

}
