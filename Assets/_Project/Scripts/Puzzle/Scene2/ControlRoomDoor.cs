using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class ControlRoomDoor : MonoBehaviour
{
    [Header("대사")]
    [SerializeField] private Scene2DialogueController dialogueController;

    [Header("도어락")]
    [SerializeField] private Canvas doorLockCanvas;


    [Header("Settings")]
    [SerializeField] private string correctPassword = "123456789";
    [SerializeField] private TextMeshProUGUI feedbackText;
    [SerializeField] private TextMeshProUGUI statusText;

    [Header("이동할 씬 설정 (현재 미사용: Scene3 이동은 오른쪽 벽 SceneTransitionWall에서 처리)")]
    [SerializeField] private string nextSceneName;

    private string passwordInput = "";
    private bool isDialogueRunning;
    private bool hasSeenFirstDialogue;

    private void Start()
    {
        doorLockCanvas.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (!SaveManager.Instance.Data.hasOpenedControlRoomDoor &&
            doorLockCanvas.gameObject.activeSelf)
        {
            if (passwordInput != "")
            {
                feedbackText.color = Color.white;
                feedbackText.text = "입력 중...";
            }

            if (passwordInput.Length == 9)
            {
                OnSubmitPassword(passwordInput);
            }
        }
    }

    public void DoorCheck()
    {
        if (!SaveManager.Instance.Data.hasOpenedControlRoomDoor)
        {
            passwordInput = "";

            statusText.text = "잠김";
            feedbackText.text = "일반 사원은 접근할 수 없습니다.";
            feedbackText.color = Color.white;

            if (!hasSeenFirstDialogue && !isDialogueRunning)
            {
                ShowFirstDialogue();
            }
        }
        else
        {
            // 이미 열린 문: 도어락만 닫음 (씬 이동은 오른쪽 벽 SceneTransitionWall에서)
            doorLockCanvas.gameObject.SetActive(false);
        }
    }

    private void ShowFirstDialogue()
    {
        isDialogueRunning = true;
        hasSeenFirstDialogue = true;

        // 도어락 작게
        SetDoorLockDialogueMode(true);

        dialogueController.FirstDoorDialogue(() =>
        {
            // 대사 끝남
            SetDoorLockDialogueMode(false);

            isDialogueRunning = false;
        });
    }
    private void ShowClearDialogue()
    {
        isDialogueRunning = true;

        SetDoorLockDialogueMode(true);

        dialogueController.DoorClearDialogue(() =>
        {
            SetDoorLockDialogueMode(false);

            isDialogueRunning = false;

            // 바로 씬 이동하지 않고 도어락만 닫음 → 플레이어가 오른쪽 벽에 닿으면 Scene3로 이동
            doorLockCanvas.gameObject.SetActive(false);
        });
    }

    private void OnSubmitPassword(string inputPassword)
    {
        if (inputPassword == correctPassword)
        {
            // 클리어 여부 저장 (Scene2 오른쪽 벽 통과 조건)
            SaveManager.Instance.SetSceneCleared(2, "FromControl");

            feedbackText.color = Color.white;
            feedbackText.text = "인증이 완료되었습니다.";

            statusText.text = "열림";
            statusText.color = Color.blue;

            isDialogueRunning = true;

            ShowClearDialogue();
        }
        else
        {
            ShowError("인증 실패: 보안 권한이 거부되었습니다.");
        }
    }

    private void ShowError(string message)
    {
        passwordInput = "";

        feedbackText.color = Color.red;
        feedbackText.text = message;
    }

    public void DeletePasswordNumber()
    {
        if (!SaveManager.Instance.Data.hasOpenedControlRoomDoor)
        {
            passwordInput = "";

            feedbackText.text = "일반 사원은 접근할 수 없습니다.";
            feedbackText.color = Color.white;
        }
    }

    public void KeyPadClickButton(string number)
    {
        if (passwordInput.Length < 9 &&
            !SaveManager.Instance.Data.hasOpenedControlRoomDoor)
        {
            passwordInput += number;
        }
    }

    public void LoadNextScene()
    {
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            VoidLog.Core.SceneTransition.Load(nextSceneName);
        }
    }

    // 대사중에 도어락 크기 축소
    private void SetDoorLockDialogueMode(bool isDialogueMode)
    {
        RectTransform canvasRect = doorLockCanvas.GetComponent<RectTransform>();

        if (isDialogueMode)
        {
            // 대사 중

            doorLockCanvas.transform.localScale =
                new Vector3(0.74f, 0.74f, 0.74f);

            canvasRect.offsetMin = new Vector2(-7f, 168f);
            canvasRect.offsetMax = new Vector2(-7f, 168f);
        }
        else
        {
            // 대사 종료

            doorLockCanvas.transform.localScale = Vector3.one;

            canvasRect.offsetMin = Vector2.zero;
            canvasRect.offsetMax = Vector2.zero;
        }
    }
}