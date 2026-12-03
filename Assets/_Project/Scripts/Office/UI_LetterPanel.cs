using TMPro;
using Unity.VisualScripting;
using UnityEngine;

//편지 오브젝트에 넣는 스크립트
// 플레이어가 접근해서 E 클릭시 편지 오브젝트 화면에 띄움
public class UI_LetterPanel : MonoBehaviour
{
    [SerializeField] private LetterSO letterData; // 편지 데이터 가져오기
    [SerializeField] private Canvas letterCanvas; // 편지 캔버스
    [SerializeField] private TextMeshProUGUI content; // 편지 캔버스 속 텍스트 
    [SerializeField] private int letterNumber; // 편지 숫자

    public void OpenLetter()
    {
        if (SaveManager.Instance != null)
        {
            switch (letterNumber)
            {
                case 1:
                    SaveManager.Instance.Data.hasOpenedLetter1 = true;
                    break;  

                case 2:
                    SaveManager.Instance.Data.hasOpenedLetter2 = true;
                    break;
                case 3:
                    SaveManager.Instance.Data.hasOpenedLetter3 = true;
                    break;
                case 4:
                    SaveManager.Instance.Data.hasOpenedLetter4 = true;
                    break;
                case 5:
                    SaveManager.Instance.Data.hasOpenedLetter5 = true;
                    break;
                case 6:
                    SaveManager.Instance.Data.hasOpenedLetter6 = true;
                    break;
                default:
                    Debug.LogWarning($"[UI_LetterPanel] 잘못된 편지 번호입니다: {letterNumber}");
                    break;
            
            }
        }

        Display();
    }

    public void CloseLetter()
    {
        letterCanvas.gameObject.SetActive(false);
    }
    
    void Display() 
    {
        // 편지내용 가져오기
        content.text=letterData.getContent();
    }

}
