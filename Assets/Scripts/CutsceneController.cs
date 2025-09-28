using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class CutsceneController : MonoBehaviour
{
    [System.Serializable]
    public class PanelDialogue
    {
        public GameObject panel;          // Your styled panel (image, borders, etc.)
        [TextArea] public string[] lines; // Multiple lines to show on this panel
        public float typingSpeed = 0.05f; // Typing speed for this panel's lines
    }

    [Header("Cutscene Setup")]
    public PanelDialogue[] cutscene;
    public Button nextButton;
    public DialoguePlayer dialoguePlayer;

    private int panelIndex = 0;
    private int lineIndex = 0;
    private int count = 0;
    private int countd = 0;
    private int counta = 0;

    void Start()
    {
        if (cutscene == null || cutscene.Length == 0)
        {
            Debug.LogError("CutsceneController: 'cutscene' is empty.");
            EndCutscene();
            return;
        }
        if (dialoguePlayer == null)
        {
            Debug.LogError("CutsceneController: 'dialoguePlayer' reference is missing.");
            return;
        }

        if (nextButton != null) nextButton.onClick.AddListener(Next);

        // Hide all panels at start
        for (int i = 0; i < cutscene.Length; i++)
        {
            if (cutscene[i].panel != null) cutscene[i].panel.SetActive(false);
        }

        ShowCurrent();
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Next();
        }
        else if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Next();
        }
        else if ((Keyboard.current != null && Keyboard.current.dKey.wasPressedThisFrame && countd ==0) ||
                 (Keyboard.current != null && Keyboard.current.rightArrowKey.wasPressedThisFrame && countd==0))
        {
            countd++;
            Next();
        }
        else if ((Keyboard.current != null && Keyboard.current.wKey.wasPressedThisFrame && counta == 0) ||
                 (Keyboard.current != null && Keyboard.current.upArrowKey.wasPressedThisFrame && counta == 0))
        {
             
            if (count != 3)
            {
                count++;
                
            }
            else
            {
                Next();
                counta++;
                count = 0;
            }
            
        }
    }

    public void Skip()
    {
        EndCutscene();
    }

    void ShowCurrent()
    {
        if (panelIndex < 0 || panelIndex >= cutscene.Length)
        {
            EndCutscene();
            return;
        }

        var current = cutscene[panelIndex];

        // Activate only the current panel
        for (int j = 0; j < cutscene.Length; j++)
        {
            bool active = (j == panelIndex);
            if (cutscene[j].panel != null) cutscene[j].panel.SetActive(active);
        }

        // If no lines, show panel art but hide dialogue box
        if (current.lines == null || current.lines.Length == 0)
        {
            dialoguePlayer.HideDialogueBox();
            return;
        }

        // Otherwise, show dialogue box and type text
        if (lineIndex < 0 || lineIndex >= current.lines.Length)
        {
            panelIndex++;
            lineIndex = 0;
            ShowCurrent();
            return;
        }

        string rawLine = current.lines[lineIndex];
        string shaped = ArabicHelper.Shape(rawLine);
        dialoguePlayer.ShowDialogueBox();
        dialoguePlayer.PlayLine(shaped, current.typingSpeed);
    }

    void Next()
    {
        // First check if DialoguePlayer is mid‑typing
        if (dialoguePlayer.TryCompleteLine())
            return;

        lineIndex++;

        if (panelIndex < cutscene.Length && lineIndex < cutscene[panelIndex].lines.Length)
        {
            ShowCurrent();
            return;
        }

        panelIndex++;
        lineIndex = 0;

        if (panelIndex < cutscene.Length)
        {
            ShowCurrent();
        }
        else
        {
            EndCutscene();
        }
    }

    void EndCutscene()
    {
        countd = 0;
        counta=0;
        SceneManager.LoadScene("Level1Scene");
    }
}
