using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

   
public class CollectibleItem : MonoBehaviour
{
    public bool isCorrectItem = false;
    [TextArea] public string itemDescription = "This is a mysterious object.";
    private bool playerInRange = false;
    private bool isExamining = false;

    private PlayerControls controls;

    void OnEnable()
    {
        if (controls == null)
        {
            controls = new PlayerControls();
            controls.Gameplay.Interact.performed += ctx => HandleInteract();
            controls.Gameplay.Cancel.performed += ctx => HandleCancel();
            controls.Gameplay.Enable();
        }
    }

    void OnDisable()
    {
        if (controls != null)
        {
            controls.Gameplay.Disable();
        }
    }

    private float interactCooldown = 0.25f; // 250 ms
    private float lastInteractTime = 0f;

    void HandleInteract()
    {
        if (Time.time - lastInteractTime < interactCooldown) return;
        lastInteractTime = Time.time;

        Debug.Log("playerInRange = " + playerInRange);

        if (!playerInRange) return;

        // Prevent collecting more than 3
        if (ItemTracker.Instance.HasGameEnded())
        {
            Debug.Log("Already collected max items!");
            return;
        }

        if (!isExamining)
        {
            isExamining = true;
            ItemUIManager.Instance.HidePrompt();
            ItemUIManager.Instance.ShowDescription(itemDescription);
        }
        else
        {

            // Collect immediately
            ItemTracker.Instance.CollectItem(isCorrectItem);

            ItemUIManager.Instance.HideDescription();
            Destroy(gameObject);
        }
    }

    void HandleCancel()
    {
        if (Time.time - lastInteractTime < interactCooldown) return;
        lastInteractTime = Time.time;

        if (isExamining)
        {
            isExamining = false;
            ItemUIManager.Instance.HideDescription();
        }
    }


    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            ItemUIManager.Instance.ShowPrompt("Press E to examine");
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            isExamining = false;
            ItemUIManager.Instance.HidePrompt();
            ItemUIManager.Instance.HideDescription();
        }
    }

    void Update()
    {
        if (playerInRange && Keyboard.current.eKey.wasPressedThisFrame)
        {
            HandleInteract();
        }

        if (playerInRange && Keyboard.current.qKey.wasPressedThisFrame)
        {
            HandleCancel();
        }
    }



}
