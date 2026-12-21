using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using VoidLog.UI;

namespace VoidLog.Core
{
    /// <summary>
    /// 프로젝트 공용 씬 전환기.
    /// 표준 흐름: (대사 종료 콜백) → SceneTransition.Load() → 페이드아웃 → 씬 로드 → 페이드인
    ///
    /// 코드에서는 SceneManager.LoadScene 대신 아래만 사용
    ///   SceneTransition.Load("Scene_02_ControlRoomEntrance");          // 기본
    ///   SceneTransition.Load("Scene_03_Control", "SpawnPoint_Left");   // 스폰 위치 지정
    ///   SceneTransition.Reload();                                      // 현재 씬 재시작
    ///
    /// 씬에 따로 배치할 필요 없음 (첫 호출 시 검은 화면 오버레이를 자동 생성, 씬이 바뀌어도 유지)
    /// 전환 중에는 IsTransitioning == true → GameInput / PlayerMovement 입력이 자동으로 막힘, 중복 호출은 무시
    /// </summary>
    public class SceneTransition : MonoBehaviour
    {
        public const float DefaultFadeOut = 1.0f;
        public const float DefaultFadeIn = 0.7f;

        // 페이드아웃 ~ 씬 로드 동안 true (입력·이동 차단). 새 씬이 뜨면 페이드인 중에도 바로 입력 가능
        public static bool IsTransitioning { get; private set; }

        // 페이드인이 끝날 때까지 true (중복 전환 방지용)
        private static bool busy;

        // ───────── 기존 컴포넌트 방식 (Opening / Ending / Replay 씬에서 사용 중, 그대로 호환) ─────────
        [SerializeField] private string nextSceneName;
        [Tooltip("연결되어 있으면 이 씬의 FadeController로 페이드아웃, 없으면 공용 오버레이 사용")]
        [SerializeField] private FadeController fadeController;
        [SerializeField] private float fadeOutDuration = 1.5f;

        public void GoToNextScene()
        {
            LoadScene(nextSceneName);
        }

        public void LoadScene(string sceneName)
        {
            Load(sceneName, null, fadeOutDuration, DefaultFadeIn, fadeController);
        }

        // ───────── 공용 정적 API ─────────

        /// <param name="sceneName">Build Settings에 등록된 씬 이름</param>
        /// <param name="spawnPointName">다음 씬 스폰 위치 이름. null이면 기존 값 유지</param>
        /// <param name="sceneFade">씬 전용 FadeController를 쓰고 싶을 때만 지정</param>
        public static void Load(string sceneName, string spawnPointName = null,
            float fadeOut = DefaultFadeOut, float fadeIn = DefaultFadeIn, FadeController sceneFade = null)
        {
            if (string.IsNullOrEmpty(sceneName))
            {
                Debug.LogWarning("[SceneTransition] 전환할 씬 이름이 비어있습니다. Inspector에서 씬 이름을 설정하세요.");
                return;
            }

            if (busy)
            {
                Debug.Log($"[SceneTransition] 이미 전환 중이라 '{sceneName}' 요청을 무시합니다.");
                return;
            }

            if (spawnPointName != null)
                SceneTransitionData.spawnPointName = spawnPointName;

            busy = true;
            IsTransitioning = true;
            Runner.StartCoroutine(Runner.Transition(sceneName, fadeOut, fadeIn, sceneFade));
        }

        /// <summary>현재 씬 다시 시작 (퍼즐 실패 등)</summary>
        public static void Reload(float fadeOut = DefaultFadeOut, float fadeIn = DefaultFadeIn)
        {
            Load(SceneManager.GetActiveScene().name, null, fadeOut, fadeIn);
        }

        // ───────── 내부: 씬이 바뀌어도 살아있는 오버레이 ─────────

        private static TransitionRunner runner;

        private static TransitionRunner Runner
        {
            get
            {
                if (runner == null)
                {
                    GameObject go = new GameObject("[SceneTransition]");
                    DontDestroyOnLoad(go);
                    runner = go.AddComponent<TransitionRunner>();
                    runner.Build();
                }
                return runner;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            // 에디터에서 Domain Reload 꺼져 있어도 플레이마다 초기화
            IsTransitioning = false;
            busy = false;
            runner = null;
        }

        private class TransitionRunner : MonoBehaviour
        {
            private Image overlay;

            public void Build()
            {
                Canvas canvas = gameObject.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 32767; // 모든 UI 위
                gameObject.AddComponent<GraphicRaycaster>(); // 전환 중 UI 클릭 차단

                GameObject imgGo = new GameObject("Fade");
                imgGo.transform.SetParent(transform, false);
                overlay = imgGo.AddComponent<Image>();
                RectTransform rt = overlay.rectTransform;
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;

                SetAlpha(0f);
            }

            public IEnumerator Transition(string sceneName, float fadeOut, float fadeIn, FadeController sceneFade)
            {
                // 1. 페이드아웃
                if (sceneFade != null && sceneFade.isActiveAndEnabled)
                {
                    bool done = false;
                    sceneFade.FadeOut(fadeOut, () => done = true);
                    // 씬 FadeController 설정 문제로 콜백이 안 와도 멈추지 않도록 시간 제한
                    float limit = Time.unscaledTime + fadeOut + 1f;
                    yield return new WaitUntil(() => done || Time.unscaledTime > limit);
                    SetAlpha(1f);
                }
                else
                {
                    yield return Fade(overlay.color.a, 1f, fadeOut);
                }

                // 2. 씬 로드 (일시정지 상태로 넘어가지 않도록)
                Time.timeScale = 1f;
                AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
                if (op == null)
                {
                    Debug.LogError($"[SceneTransition] '{sceneName}' 씬을 불러올 수 없습니다. Build Settings 등록 여부를 확인하세요.");
                    SetAlpha(0f);
                    IsTransitioning = false;
                    busy = false;
                    yield break;
                }
                while (!op.isDone) yield return null;
                yield return null; // 새 씬 Start() 한 프레임 대기
                IsTransitioning = false; // 새 씬 입력 허용 (입장 대사를 페이드인 중에도 넘길 수 있게)

                // 3. 페이드인
                yield return Fade(1f, 0f, fadeIn);
                busy = false;
            }

            private IEnumerator Fade(float from, float to, float duration)
            {
                if (duration <= 0f)
                {
                    SetAlpha(to);
                    yield break;
                }

                float t = 0f;
                while (t < duration)
                {
                    t += Time.unscaledDeltaTime; // timeScale 0이어도 진행
                    SetAlpha(Mathf.Lerp(from, to, Mathf.Clamp01(t / duration)));
                    yield return null;
                }
                SetAlpha(to);
            }

            private void SetAlpha(float a)
            {
                overlay.color = new Color(0f, 0f, 0f, a);
                overlay.raycastTarget = a > 0f;
                overlay.enabled = a > 0f;
            }
        }
    }
}
