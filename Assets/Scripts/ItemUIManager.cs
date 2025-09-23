using UnityEngine;
using TMPro;
using ArabicSupport;




public class ItemUIManager : MonoBehaviour
{
    public static ItemUIManager Instance;

    public TextMeshProUGUI promptText;
    public TextMeshProUGUI descriptionText;

    void Awake()
    {
        Instance = this;
        HidePrompt();
        HideDescription();
    }

    public void ShowPrompt(string message)
    {
        promptText.text = message;
        promptText.gameObject.SetActive(true);
    }

    public void HidePrompt()
    {
        promptText.gameObject.SetActive(false);
    }

    public void ShowDescription(string message)
    {
        string fixedText = ArabicFixer.Fix(message, true, true);
        descriptionText.text = fixedText + "\n\n[E] Accept   [Q] Cancel";

        descriptionText.gameObject.SetActive(true);
    }

    public void HideDescription()
    {
        descriptionText.gameObject.SetActive(false);
    }
}

