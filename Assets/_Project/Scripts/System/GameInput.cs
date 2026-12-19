using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using VoidLog.Core;

/// <summary>
/// 프로젝트 공용 입력 규칙 (키를 바꿀 땐 여기만 수정)
///   - 모든 상호작용 : E
///   - 대사 넘기기   : Space 또는 좌클릭
/// 씬 전환(페이드) 중에는 둘 다 false
/// </summary>
public static class GameInput
{
    public const KeyCode InteractKey = KeyCode.E;
    public const KeyCode NextDialogueKey = KeyCode.Space;

    // 모든 상호작용
    public static bool InteractDown =>
        !SceneTransition.IsTransitioning && Input.GetKeyDown(InteractKey);

    // 대사 넘기기 (버튼·입력창 같은 조작 UI 위 클릭은 제외 → 버튼 누를 때 대사까지 넘어가는 문제 방지)
    public static bool NextDialogueDown =>
        !SceneTransition.IsTransitioning &&
        (Input.GetKeyDown(NextDialogueKey) ||
         (Input.GetMouseButtonDown(0) && !IsPointerOverSelectable()));

    private static readonly List<RaycastResult> raycastResults = new List<RaycastResult>();

    // 대사창 같은 일반 이미지 위 클릭은 허용, Button/InputField/Toggle/Slider 위 클릭만 제외
    private static bool IsPointerOverSelectable()
    {
        EventSystem es = EventSystem.current;
        if (es == null) return false;

        PointerEventData data = new PointerEventData(es) { position = Input.mousePosition };
        raycastResults.Clear();
        es.RaycastAll(data, raycastResults);

        foreach (RaycastResult r in raycastResults)
        {
            if (r.gameObject != null && r.gameObject.GetComponentInParent<Selectable>() != null)
                return true;
        }
        return false;
    }
}
