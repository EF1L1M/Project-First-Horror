using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace HorrorFramework.Core
{
    /// <summary>
    /// Persistent async scene transition manager with atmospheric loading screen,
    /// chapter unlocking, and seamless Trilogy progression (Hub -> Jilid I -> Jilid II -> Jilid III).
    /// </summary>
    public class SceneTransitionManager : MonoBehaviour
    {
        public static SceneTransitionManager Instance { get; private set; }

        public const string SceneHub = "TrilogyMainMenu";
        public const string SceneJilid1 = "Jilid1_BengkelPorselen";
        public const string SceneJilid2 = "Jilid2_ParaPenghuniBawahLantai";
        public const string SceneJilid3 = "Jilid3_RumahTanpaDinding";
        public const string SceneSandbox = "HorrorPrototype";

        private CanvasGroup _fadeGroup;
        private Text _loadingTitleText;
        private Text _loadingQuoteText;
        private Image _progressBarFill;
        private bool _isLoading;

        public static SceneTransitionManager EnsureInstance()
        {
            if (Instance != null) return Instance;
            var go = new GameObject("SceneTransitionManager");
            return go.AddComponent<SceneTransitionManager>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            BuildOverlayCanvas();
        }

        private void BuildOverlayCanvas()
        {
            var canvasGo = new GameObject("LoadingScreenCanvas");
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 999;
            var sc = canvasGo.AddComponent<CanvasScaler>();
            sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            sc.referenceResolution = new Vector2(1920, 1080);

            var bg = new GameObject("FadeBg");
            bg.transform.SetParent(canvasGo.transform, false);
            var bgRt = bg.AddComponent<RectTransform>();
            bgRt.anchorMin = Vector2.zero; bgRt.anchorMax = Vector2.one;
            bgRt.offsetMin = Vector2.zero; bgRt.offsetMax = Vector2.zero;
            bg.AddComponent<Image>().color = new Color(0.015f, 0.016f, 0.02f, 1f);
            _fadeGroup = bg.AddComponent<CanvasGroup>();
            _fadeGroup.alpha = 0f;
            _fadeGroup.blocksRaycasts = false;

            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Font.CreateDynamicFontFromOSFont("Arial", 18);

            var titleGo = new GameObject("LoadingTitle");
            titleGo.transform.SetParent(bg.transform, false);
            var tRt = titleGo.AddComponent<RectTransform>();
            tRt.anchorMin = tRt.anchorMax = new Vector2(0.5f, 0.58f);
            tRt.sizeDelta = new Vector2(1100, 64);
            _loadingTitleText = titleGo.AddComponent<Text>();
            _loadingTitleText.font = font; _loadingTitleText.fontSize = 36; _loadingTitleText.alignment = TextAnchor.MiddleCenter;
            _loadingTitleText.color = new Color(0.92f, 0.92f, 0.95f);

            var quoteGo = new GameObject("LoadingQuote");
            quoteGo.transform.SetParent(bg.transform, false);
            var qRt = quoteGo.AddComponent<RectTransform>();
            qRt.anchorMin = qRt.anchorMax = new Vector2(0.5f, 0.48f);
            qRt.sizeDelta = new Vector2(1050, 72);
            _loadingQuoteText = quoteGo.AddComponent<Text>();
            _loadingQuoteText.font = font; _loadingQuoteText.fontSize = 20; _loadingQuoteText.alignment = TextAnchor.MiddleCenter;
            _loadingQuoteText.color = new Color(0.72f, 0.74f, 0.8f);

            var barBg = new GameObject("ProgressBg");
            barBg.transform.SetParent(bg.transform, false);
            var bRt = barBg.AddComponent<RectTransform>();
            bRt.anchorMin = bRt.anchorMax = new Vector2(0.5f, 0.34f);
            bRt.sizeDelta = new Vector2(560, 10);
            barBg.AddComponent<Image>().color = new Color(0.14f, 0.15f, 0.18f, 1f);

            var barFill = new GameObject("ProgressFill");
            barFill.transform.SetParent(barBg.transform, false);
            var fRt = barFill.AddComponent<RectTransform>();
            fRt.anchorMin = Vector2.zero; fRt.anchorMax = Vector2.one;
            fRt.offsetMin = Vector2.zero; fRt.offsetMax = Vector2.zero;
            _progressBarFill = barFill.AddComponent<Image>();
            _progressBarFill.color = new Color(0.95f, 0.82f, 0.42f);
            _progressBarFill.type = Image.Type.Filled;
            _progressBarFill.fillMethod = Image.FillMethod.Horizontal;
            _progressBarFill.fillAmount = 0f;
        }

        public static string GetNextChapterScene(string currentSceneName)
        {
            return currentSceneName switch
            {
                SceneJilid1 => SceneJilid2,
                SceneJilid2 => SceneJilid3,
                _ => SceneHub
            };
        }

        public void LoadChapter(string sceneName)
        {
            if (_isLoading) return;
            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogWarning($"[SceneTransitionManager] Scene '{sceneName}' is not in Build Settings yet. Run 'Tools > Horror Game > Build Full Trilogy + Main Hub (Beta)' first!");
                return;
            }
            StartCoroutine(LoadRoutine(sceneName));
        }

        private IEnumerator LoadRoutine(string sceneName)
        {
            _isLoading = true;
            Time.timeScale = 1f;
            _fadeGroup.blocksRaycasts = true;

            (_loadingTitleText.text, _loadingQuoteText.text) = sceneName switch
            {
                SceneJilid1 => ("JILID I: BENGKEL PORSELEN", "\"Semakin banyak yang kau potong, semakin bersih dan ringan dirimu terasa...\""),
                SceneJilid2 => ("JILID II: PARA PENGHUNI BAWAH LANTAI", "\"Hanya lewat mata yang menangis, ilusi kesempurnaan bisa terlihat.\""),
                SceneJilid3 => ("JILID III: RUMAH TANPA DINDING", "\"Kesehatan jiwa bukan benteng tanpa celah, melainkan runtuhnya semua dinding penyekat.\""),
                SceneSandbox => ("SANDBOX PROTOTYPE", "\"Uji mekanik stealth, AI Director, dan Generator.\""),
                _ => ("TRILOGI: RUMAH TANPA DINDING", "\"Memuat Menu Utama...\"")
            };

            // Fade to black
            float t = 0f;
            while (t < 0.45f)
            {
                t += Time.unscaledDeltaTime;
                _fadeGroup.alpha = Mathf.Clamp01(t / 0.45f);
                yield return null;
            }

            AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
            op.allowSceneActivation = false;
            while (op.progress < 0.9f)
            {
                if (_progressBarFill != null) _progressBarFill.fillAmount = Mathf.Clamp01(op.progress / 0.9f);
                yield return null;
            }
            if (_progressBarFill != null) _progressBarFill.fillAmount = 1f;
            yield return new WaitForSecondsRealtime(0.45f);

            op.allowSceneActivation = true;
            while (!op.isDone) yield return null;

            // Fade back in
            t = 0.5f;
            while (t > 0f)
            {
                t -= Time.unscaledDeltaTime;
                _fadeGroup.alpha = Mathf.Clamp01(t / 0.5f);
                yield return null;
            }

            _fadeGroup.alpha = 0f;
            _fadeGroup.blocksRaycasts = false;
            _isLoading = false;
        }
    }
}
