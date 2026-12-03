using UnityEngine;

public class Scene1DialogueController : MonoBehaviour
{
    [SerializeField] private TextAsset sceneDialogueCSV;

   void Start()
    {
        DialogueManager.Instance.LoadDialogueDatabase(sceneDialogueCSV);
    }


    // 퍼즐 오픈 없이 지나갈 때
    public void Unopened()
    {
        if (DialogueManager.Instance == null) return;

        DialogueManager.Instance.StartDialogueGroup(
            "Unopened",
            () =>
            {
                Debug.Log("[Scene1] 편지 미오픈 대사 종료");
            }
        );
    }

    // 편지 열람 후
    public void LetterDialogue()
    {
        if (DialogueManager.Instance == null ||
        SaveManager.Instance == null ||
        SaveManager.Instance.Data.hasShownLetter1Dialogue) return;

        DialogueManager.Instance.StartDialogueGroup(
            "FirstLetterOpen",
            () =>
            {
                SaveManager.Instance.Data.hasShownLetter1Dialogue = true;
                Debug.Log("[Scene1] 편지 대사 종료");
            }
        );
    }

    // 모니터 열람 후
    public void MonitorDialogue()
    {
        if (DialogueManager.Instance == null ||
        SaveManager.Instance == null ||
         !SaveManager.Instance.Data.hasOpenedMoniter ||
         SaveManager.Instance.Data.hasShownMoniterDialogue) return;

        DialogueManager.Instance.StartDialogueGroup(
            "MoniterOpen",
            () =>
            {
                SaveManager.Instance.Data.hasShownMoniterDialogue = true;
                Debug.Log("[Scene1] 모니터 대사 종료");
            }
        );
    }

    // 지도를 안 본 상태에서 다음 맵 이동 시도

    public void MapRequiredDialogue(System.Action onFinished = null)
    {
        if (DialogueManager.Instance == null)
        {
            onFinished?.Invoke();
            return;
        }

        DialogueManager.Instance.StartDialogueGroup(
            "MapLocked",
            () =>
            {
                Debug.Log("[Scene1] 지도 확인 필요 대사 종료");
                onFinished?.Invoke();
            }
        );
    }
}