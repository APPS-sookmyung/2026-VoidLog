using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using VoidLog.Core;

/// <summary>
/// 프로젝트 공용 입력 규칙 (키를 바꿀 땐 여기만 수정)
///   - 모든 상호작용 : E
///   - 대사 넘기기   : Space 또는 좌클릭
/// 씬 전환(페이드아웃~로드) 중에는 둘 다 false
/// </summary>
public static class GameInput
{
    public const KeyCode InteractKey = KeyCode.E;
    public const KeyCode NextDialogueKey = KeyCode.Space;

    // 모든 상호작용
    public static bool InteractDown =>
        !SceneTransition.IsTransitioning && Input.GetKeyDown(InteractKey);

    // 대사 넘기기 (대사창 밖의 버튼·입력창 위 클릭은 제외 → 버튼 누를 때 대사까지 넘어가는 문제 방지)
    public static bool NextDialogueDown =>
        !SceneTransition.IsTransitioning &&
        (Input.GetKeyDown(NextDialogueKey) ||
         (Input.GetMouseButtonDown(0) && !IsPointerOverOtherSelectable()));

    /// <summary>
    /// 자동 넘김 대기: duration초가 지나거나 Space/좌클릭이 들어오면 끝남.
    /// (타이핑 스킵에 쓴 입력이 바로 다음 줄까지 넘기지 않도록 한 프레임 쉬고 시작)
    /// </summary>
    public static IEnumerator WaitForNextOrTimeout(float duration)
    {
        yield return null;
        float end = Time.time + duration;
        while (Time.time < end)
        {
            if (NextDialogueDown) yield break;
            yield return null;
        }
    }

    // ───────── 대사창 UI 등록 (대사창 안의 버튼 위 클릭은 '다음 대사'로 인정) ─────────
    private static readonly List<Transform> dialogueRoots = new List<Transform>();

    public static void RegisterDialogueUI(Transform root)
    {
        if (root != null && !dialogueRoots.Contains(root)) dialogueRoots.Add(root);
    }

    public static void UnregisterDialogueUI(Transform root)
    {
        dialogueRoots.Remove(root);
    }

    // 선택된 UI 해제 (선택된 버튼이 Space=Submit 으로 같이 눌리는 문제 방지)
    public static void ClearUISelection()
    {
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
    }

    private static readonly List<RaycastResult> raycastResults = new List<RaycastResult>();

    private static bool IsPointerOverOtherSelectable()
    {
        EventSystem es = EventSystem.current;
        if (es == null) return false;

        PointerEventData data = new PointerEventData(es) { position = Input.mousePosition };
        raycastResults.Clear();
        es.RaycastAll(data, raycastResults);

        dialogueRoots.RemoveAll(t => t == null);
        foreach (RaycastResult r in raycastResults)
        {
            if (r.gameObject == null) continue;
            if (IsUnderDialogueUI(r.gameObject.transform)) continue;
            Selectable s = r.gameObject.GetComponentInParent<Selectable>();
            if (s != null && s.IsInteractable()) return true;
        }
        return false;
    }

    private static bool IsUnderDialogueUI(Transform t)
    {
        foreach (Transform root in dialogueRoots)
            if (t.IsChildOf(root)) return true;
        return false;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        dialogueRoots.Clear();
    }
}
