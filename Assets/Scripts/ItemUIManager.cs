using ArabicSupport;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Rendering.ProbeAdjustmentVolume;




public class ItemUIManager : MonoBehaviour
{
    public static ItemUIManager Instance;

    public TextMeshProUGUI promptText;
    public TextMeshProUGUI descriptionText;
    public DialoguePlayer dialoguePlayer;

    public float typingSpeed = 0.2f;

    void Awake()
    {
        Instance = this;
        HidePrompt();
       HideDescription();
    }

    public void ShowPrompt(string message)
    {
        string rawPrompt = "اضغط E للفحص";
        string fixedPrompt = ArabicFixer.Fix(rawPrompt, true, true);
        promptText.text = fixedPrompt;

        promptText.gameObject.SetActive(true);
    }

    public void HidePrompt()
    {
        promptText.gameObject.SetActive(false);
    }

    private bool waitingForChoice = false;

    public void ShowDescription(string message)
    {
        string fixedText = ArabicFixer.Fix(message, true, true);
        dialoguePlayer.ShowDialogueBox();
        dialoguePlayer.PlayLine(fixedText, typingSpeed);

        waitingForChoice = true;
    }

    void Update()
    {
        if (waitingForChoice && (Keyboard.current.spaceKey.wasPressedThisFrame || Mouse.current.leftButton.wasPressedThisFrame))
        {
            waitingForChoice = false;

            string ePrompt = "E ايوة";
            string qPrompt = "Q سبنى افكر تانى";
            string choiceText = ArabicFixer.Fix(ePrompt, true, true) + "   " + ArabicFixer.Fix(qPrompt, true, true);

            dialoguePlayer.PlayLine(choiceText, typingSpeed);
        }
    }




    public void HideDescription()
    {
      // descriptionText.gameObject.SetActive(false);
        dialoguePlayer.HideDialogueBox();
    }
}

