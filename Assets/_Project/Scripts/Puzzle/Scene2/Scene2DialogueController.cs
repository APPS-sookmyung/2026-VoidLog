using System;
using UnityEngine;

public class Scene2DialogueController : MonoBehaviour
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
                Debug.Log("[Scene2] 도어락 미열람 대사 종료");
            }
        );
    }

    // 도어락 최초 열람 시 대사 출력
    public void FirstDoorDialogue(Action onFinished = null)
    {
        if (DialogueManager.Instance == null ||SaveManager.Instance == null)
        return;

        // 이미 열람했다면 대사 생략
        if (SaveManager.Instance.Data.hasOpenedDoorlock)
        {
            onFinished?.Invoke();
            return;
        }

        // 도어락 열람 여부 저장
        SaveManager.Instance.Data.hasOpenedDoorlock = true;

        DialogueManager.Instance.StartDialogueGroup(
            "DoorLockLocked",
            () =>
            {
                onFinished?.Invoke();
            }
        );
    }

    // 도어락 열었을 때 대사 출력
    public void DoorClearDialogue(Action onFinished = null)
    {
        DialogueManager.Instance.StartDialogueGroup(
            "DoorLClear",
            () =>
            {
                onFinished?.Invoke();
            }
        );
    }
}
