using UnityEngine;

// 벽에 닿으면 다음 씬으로 이동 (Collider2D 필요)
// - 통과 조건 없음(0): 콜라이더를 Is Trigger로 두고 사용 (기존 방식 그대로)
// - 통과 조건 있음(2~6): 해당 씬 퍼즐을 클리어하기 전엔 일반 벽처럼 막고,
//   클리어하면 자동으로 Trigger로 바뀌어 닿는 순간 이동. (Is Trigger 체크 여부는 상관없음)
public class SceneTransitionWall : MonoBehaviour
{
    [Header("이동할 씬")]
    [SerializeField] private string nextSceneName;

    [Header("다음 씬의 시작 위치 이름")]
    [SerializeField] private string spawnPointName;

    [Header("통과 조건: 이 씬 번호의 퍼즐을 클리어해야 통과 (0 = 조건 없음)")]
    [Tooltip("2 = 통제실 도어락, 3 = 레버 퍼즐, 4 = 스도쿠, 5 = 기록실 비밀번호, 6 = 미로")]
    [SerializeField] private int requiredClearedScene = 0;

    private Collider2D wallCollider;
    private bool isLocked;

    private void Start()
    {
        wallCollider = GetComponent<Collider2D>();

        if (requiredClearedScene <= 0)
            return; // 조건 없음: 콜라이더 설정 그대로 사용

        if (wallCollider == null)
        {
            Debug.LogWarning($"[SceneTransitionWall] {name}: Collider2D가 없습니다.");
            return;
        }

        isLocked = !IsConditionMet();
        wallCollider.isTrigger = !isLocked; // 잠겨 있으면 벽, 열리면 통과 트리거
    }

    private void Update()
    {
        // 씬 안에서 퍼즐을 클리어하는 순간 벽을 통로로 전환
        if (isLocked && IsConditionMet())
        {
            isLocked = false;
            if (wallCollider != null) wallCollider.isTrigger = true;
            Debug.Log($"[SceneTransitionWall] {name}: Scene{requiredClearedScene} 클리어 → 통과 가능");
        }
    }

    private bool IsConditionMet()
    {
        if (requiredClearedScene <= 0) return true;
        if (SaveManager.Instance == null) return true; // 씬 단독 테스트 시 막히지 않도록
        return SaveManager.Instance.IsSceneCleared(requiredClearedScene);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player") || isLocked)
            return;

        LoadNextScene();
    }

    public void LoadNextScene()
    {
        // 스폰 위치는 SceneTransition.Load에서 설정
        VoidLog.Core.SceneTransition.Load(nextSceneName, spawnPointName);
    }
}
