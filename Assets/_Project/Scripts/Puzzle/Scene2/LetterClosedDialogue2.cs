using UnityEngine;

public class LetterClosedDialogue2 : MonoBehaviour
{
    [SerializeField] private Scene2DialogueController scene2DialogueController;
    [SerializeField] private Collider2D blockCollider;

    private void Start()
    {
        if (SaveManager.Instance != null && SaveManager.Instance.Data.hasOpenedDoorlock)
        {
            blockCollider.enabled = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        if (SaveManager.Instance == null)
            return;

        if (SaveManager.Instance.Data.hasOpenedDoorlock)
        {
            blockCollider.enabled = false;
            return;
        }

        scene2DialogueController.Unopened();
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        if (SaveManager.Instance != null &&
            SaveManager.Instance.Data.hasOpenedDoorlock)
        {
            blockCollider.enabled = false;
        }
    }
}
