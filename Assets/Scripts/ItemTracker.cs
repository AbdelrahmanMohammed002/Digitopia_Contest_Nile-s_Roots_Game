using TMPro;
using UnityEngine;

public class ItemTracker : MonoBehaviour
{
    public static ItemTracker Instance;

    [Header("UI")]
    public TextMeshProUGUI counterText;

    [Header("Tracking")]
    public int correctItemsCollected = 0;
    public int notCorrectItemsCollected = 0;
    public int totalCorrectItems = 3;   // how many items must be collected
    public int badItemThreshold = 2;    // 2 or more wrong items = bad ending

    private bool gameEnded = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        correctItemsCollected = 0;
        notCorrectItemsCollected = 0;
        UpdateUI();
    }

    public void CollectItem(bool isCorrect)
    {
        if (gameEnded) return;

        if (isCorrect)
            correctItemsCollected++;
        else
            notCorrectItemsCollected++;

        UpdateUI();

        int totalCollected = correctItemsCollected + notCorrectItemsCollected;

        if (totalCollected >= totalCorrectItems)
        {
            EndGame();
        }
    }

    private void UpdateUI()
    {
        if (counterText != null)
        {
            int totalCollected = correctItemsCollected + notCorrectItemsCollected;
            counterText.text = totalCollected + "/" + totalCorrectItems;
        }
    }

    private void EndGame()
    {
        gameEnded = true;

        if (notCorrectItemsCollected >= badItemThreshold)
            TriggerBadEnding();
        else
            TriggerGoodEnding();
    }

    private void TriggerGoodEnding()
    {
        Debug.Log("✅ Good ending triggered!");
        // TODO: show good ending UI, stop player, etc.
    }

    private void TriggerBadEnding()
    {
        Debug.Log("❌ Bad ending triggered!");
        // TODO: show bad ending UI, stop player, etc.
    }

    public bool HasGameEnded()
    {
        return gameEnded;
    }
}
