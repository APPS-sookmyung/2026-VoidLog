using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class DialogueViewer : MonoBehaviour
{
    [Header("UI 연결")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TextMeshProUGUI speakerText;
    [SerializeField] private TextMeshProUGUI dialogueText;

    [Header("캐릭터 이미지")]
    [SerializeField] private Image portraitImage;
    // 잘라둔 Sprite 전부 넣기
    [SerializeField] private Sprite[] portraits;

    [Header("연출 설정")]
    [SerializeField] private float typingSpeed = 0.04f;

    public bool IsTyping { get; private set; } = false;
    private Coroutine typingCoroutine;
    private string fullSentence;

    private PlayerMovement playerMovement;

    private void Awake()
    {
        EnsurePlayerReference();

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        if (portraitImage != null)
            portraitImage.gameObject.SetActive(false);
    }

    private void EnsurePlayerReference()
    {
        if (playerMovement == null)
        {
            playerMovement = FindAnyObjectByType<PlayerMovement>();
        }
    }

    // 대사창 열릴 때
     public void OpenPanel()
    {
        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(true);
            GameInput.RegisterDialogueUI(dialoguePanel.transform); // 대사창 위 클릭도 '다음 대사'로 처리
        }
        GameInput.ClearUISelection(); // 선택된 버튼이 Space에 눌리는 문제 방지
        // 대사창이 열리면 이동 차단
        PlayerMovement.Instance?.setCanMove(false);
    }

    public void ClosePanel()
    {
        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
            GameInput.UnregisterDialogueUI(dialoguePanel.transform);
        }
        // 대사창이 닫히면 이동 허용
        PlayerMovement.Instance?.setCanMove(true);
    }
    public void ShowText(string speaker, string sentence, string portraitName)
    {
        if (speakerText != null)
            speakerText.text = speaker;

        SetPortrait(portraitName);
        
        fullSentence = sentence;

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(TypeSentenceCoroutine(sentence));
    }

    // CSV의 Portrait 이름에 맞는 Sprite 찾기
    private void SetPortrait(string portraitName)
    {
        if (portraitImage == null)
            return;

        // Portrait가 비어 있으면 이미지 숨김
        if (string.IsNullOrEmpty(portraitName))
        {
            portraitImage.gameObject.SetActive(false);
            return;
        }

        foreach (Sprite portrait in portraits)
        {
            if (portrait == null)
                continue;

            if (portrait.name == portraitName)
            {
                portraitImage.sprite = portrait;
                portraitImage.gameObject.SetActive(true);
                return;
            }
        }

        // 해당 이름의 이미지가 없으면 숨김
        portraitImage.gameObject.SetActive(false);

        Debug.LogWarning(
            $"[DialogueViewer] Portrait '{portraitName}'을 찾을 수 없습니다."
        );
    }
    private IEnumerator TypeSentenceCoroutine(string sentence)
    {
        IsTyping = true;
        if (dialogueText != null)
            dialogueText.text = "";

        foreach (char letter in sentence)
        {
            if (dialogueText != null)
                dialogueText.text += letter;

            yield return new WaitForSeconds(typingSpeed);
        }

        IsTyping = false;
    }

    public void SkipTyping()
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        if (dialogueText != null)
            dialogueText.text = fullSentence;

        IsTyping = false;
    }
}