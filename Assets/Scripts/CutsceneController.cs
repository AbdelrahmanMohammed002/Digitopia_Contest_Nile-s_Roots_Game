using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem;


public class CutsceneController : MonoBehaviour
{
    public GameObject[] panels;
    public TextMeshProUGUI dialogueText;
    public string[] dialogueLines;
    public Button nextButton;

    int index = 0;

    void Start()
    {
        // Hide all panels, show first
        for (int i = 0; i < panels.Length; i++) panels[i].SetActive(false);
        Show(index);

    }

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Next();
        }
    }

    public void Skip()
    {
        SceneManager.LoadScene("Level1Scene");
    }



    void Show(int i)
    {
        for (int j = 0; j < panels.Length; j++) panels[j].SetActive(j == i);
        string rawLine = dialogueLines[i];
        dialogueText.text = ArabicHelper.Shape(rawLine);

    }

    void Next()
    {
        index++;
        if (index < panels.Length)
        {
            Show(index);
        }
        else
        {
            // End of cutscene → load Level 1
            UnityEngine.SceneManagement.SceneManager.LoadScene("Level1Scene");
        }
    }
}
