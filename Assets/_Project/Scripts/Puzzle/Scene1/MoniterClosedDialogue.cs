using UnityEngine;

public class MoniterClosedDialogue : MonoBehaviour
{
   [SerializeField] private Scene1DialogueController scene1DialogueController;
    [SerializeField] private Collider2D blockCollider;

    private void Start()
    {
        if (SaveManager.Instance != null && SaveManager.Instance.Data.hasOpenedLetter1)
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

        if (SaveManager.Instance.Data.hasOpenedMoniter)
        {
            blockCollider.enabled = false;
            return;
        }

        scene1DialogueController.Unopened();
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        if (SaveManager.Instance != null &&
            SaveManager.Instance.Data.hasOpenedMoniter)
        {
            blockCollider.enabled = false;
        }
    }
}
