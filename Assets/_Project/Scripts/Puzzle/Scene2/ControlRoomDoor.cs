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
    [SerializeField] private GameObject interactionText;
[SerializeField] private InteractableObject interactableObject;


    [Header("Settings")]
    [SerializeField] private string correctPassword = "123456789";
    [SerializeField] private TextMeshProUGUI feedbackText;
    [SerializeField] private TextMeshProUGUI passwordDisplay;
    [SerializeField] private TextMeshProUGUI statusText;

    [Header("이동할 씬 설정 (현재 미사용: Scene3 이동은 오른쪽 벽 SceneTransitionWall에서 처리)")]
    [SerializeField] private string nextSceneName;

    private string passwordInput = "";
    private bool isDialogueRunning;
    private bool hasSeenFirstDialogue;
    private bool isCheckingPassword;
    private Color defaultPasswordColor;

    private void UpdatePasswordDisplay()
    {
        string display = "";

        for (int i = 0; i < 9; i++)
        {
            if (i < passwordInput.Length)
                display += "● ";
            else
                display += "○ ";
        }

    passwordDisplay.text = display;
}

    private void Start()
    {
        defaultPasswordColor = passwordDisplay.color;
        doorLockCanvas.gameObject.SetActive(false);

        if (SaveManager.Instance != null && SaveManager.Instance.Data.hasOpenedControlRoomDoor)
    {
        DisableDoorInteraction();
    }
    }

    private void Update()
    {
        if (isCheckingPassword || isDialogueRunning)
        return;
        if (!SaveManager.Instance.Data.hasOpenedControlRoomDoor &&
            doorLockCanvas.gameObject.activeSelf)
        {
            if (passwordInput != "")
            {
                feedbackText.color = new Color(0.764151f, 0.764151f, 0.764151f, 1f);
                feedbackText.text = "입력 중...";
            }

            if (passwordInput.Length == 9)
            {
                OnSubmitPassword(passwordInput);
            }
        }
    }

    //상호작용 비활성 함수
    private void DisableDoorInteraction()
    {
        interactionText.SetActive(false);
        interactableObject.enabled = false;
    }
    public void DoorCheck()
    {
        if (!SaveManager.Instance.Data.hasOpenedControlRoomDoor)
        {
            passwordInput = "";
            UpdatePasswordDisplay();

            statusText.text = "잠김";
            feedbackText.text = "보안 코드 입력 대기";
            feedbackText.color = new Color(0.764151f, 0.764151f, 0.764151f, 1f);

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

            DisableDoorInteraction();
        });
    }

    private void OnSubmitPassword(string inputPassword)
    {
        if (inputPassword == correctPassword)
        {
            // 클리어 여부 저장 (Scene2 오른쪽 벽 통과 조건)
            SaveManager.Instance.SetSceneCleared(2, "FromControl");

            passwordDisplay.color = new Color(0.4f, 0.85f, 0.75f);

            feedbackText.color = new Color(0.4f, 0.85f, 0.75f);
            feedbackText.text = "인증 완료 : 접근 허가";

            statusText.text = "열림";
            statusText.color = new Color(0.4f, 0.85f, 0.75f);

            isDialogueRunning = true;

            ShowClearDialogue();
        }
        else
        {
            ShowError("인증 실패 : 접근 거부");
        }
    }

    private void ShowError(string message)
    {
        StartCoroutine(PasswordErrorEffect(message));
    }

    private IEnumerator PasswordErrorEffect(string message)
    {
        isCheckingPassword = true;

        Color errorColor = new Color(0.8f, 0.29f, 0.29f);

        passwordDisplay.color = errorColor;
        feedbackText.color = errorColor;
        feedbackText.text = message;

        yield return new WaitForSecondsRealtime(0.4f);

        passwordInput = "";
        UpdatePasswordDisplay();

        passwordDisplay.color = defaultPasswordColor;

        isCheckingPassword = false;
    }

    public void DeletePasswordNumber()
    {
        if (isCheckingPassword || isDialogueRunning)
        return;
        if (!SaveManager.Instance.Data.hasOpenedControlRoomDoor)
        {
            passwordInput = "";
            UpdatePasswordDisplay();


            feedbackText.text = "일반 사원은 접근할 수 없습니다.";
            feedbackText.color = new Color(0.764151f, 0.764151f, 0.764151f, 1f);
        }
    }

    public void KeyPadClickButton(string number)
    {
        if (isCheckingPassword || isDialogueRunning)
        return;
        if (passwordInput.Length < 9 &&
            !SaveManager.Instance.Data.hasOpenedControlRoomDoor)
        {
            passwordInput += number;
            UpdatePasswordDisplay();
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