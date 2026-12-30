using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// 通关结算管理器：画面整体变灰，居中显示“回到主菜单”（左）和“下一关”（右）。
/// 由 FinishTrigger 在玩家到达终点平台时调用 Complete() 触发。
/// 结算界面由代码生成，放进任意关卡场景都可以直接用。
/// </summary>
public class FinishManager : MonoBehaviour
{
    [Header("通关后按钮")]
    [Tooltip("点击“下一关”加载的场景名；如果该场景不在 Build Settings 里会自动改为回选关界面")]
    public string nextSceneName = "Level2";
    [Tooltip("点击“回到主菜单”加载的场景名")]
    public string menuSceneName = "MainMenuScene";
    [Tooltip("没有下一关时回到的场景")]
    public string fallbackSceneName = "LevelSelectScene";

    [Header("可选引用")]
    [Tooltip("通关时暂停的背景音乐（不填也可以）")]
    public AudioSource bgm;

    [Header("结算界面配色")]
    public Color dimColor = new Color(0.06f, 0.07f, 0.11f, 0.78f);
    public Color titleColor = new Color(1f, 1f, 1f, 1f);
    public Color subtitleColor = new Color(0.80f, 0.83f, 0.92f, 1f);
    public Color menuButtonColor = new Color(0.36f, 0.40f, 0.52f, 1f);
    public Color nextButtonColor = new Color(0.94f, 0.45f, 0.64f, 1f);

    /// <summary>是否已经通关（防止重复触发）。</summary>
    public bool IsFinished { get; private set; }

    private Canvas finishCanvas;
    private Settings settings;

    private void Awake()
    {
        Time.timeScale = 1f;
        settings = FindObjectOfType<Settings>();
        if (finishCanvas == null) finishCanvas = BuildUI();
        if (finishCanvas != null) finishCanvas.gameObject.SetActive(false);
    }

    /// <summary>到达终点：冻结游戏，显示结算界面。</summary>
    public void Complete()
    {
        if (IsFinished) return;
        IsFinished = true;

        // 结算期间禁用 Esc 暂停面板，避免两个界面叠在一起
        if (settings != null) settings.enabled = false;

        if (finishCanvas == null) finishCanvas = BuildUI();
        if (finishCanvas != null) finishCanvas.gameObject.SetActive(true);

        Time.timeScale = 0f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        if (bgm != null) bgm.Pause();
    }

    /// <summary>“回到主菜单”按钮。</summary>
    public void OnMenuButtonClicked()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }

    /// <summary>“下一关”按钮：有下一关就去下一关，没有就回选关界面。</summary>
    public void OnNextLevelButtonClicked()
    {
        Time.timeScale = 1f;
        if (string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(fallbackSceneName);
            return;
        }

        int buildIndex = SceneUtility.GetBuildIndexByScenePath("Assets/Scenes/" + nextSceneName + ".unity");
        bool canLoad = Application.CanStreamedLevelBeLoaded(nextSceneName);
        Debug.Log("[FinishManager] 点击“下一关”: 目标场景=" + nextSceneName + " buildIndex=" + buildIndex + " canLoad=" + canLoad);

        if (buildIndex >= 0)
        {
            SceneManager.LoadScene(buildIndex);
            return;
        }
        if (canLoad)
        {
            SceneManager.LoadScene(nextSceneName);
            return;
        }

        Debug.LogWarning("[FinishManager] 无法加载 " + nextSceneName + "：它不在当前 Build Settings 里。请到 File > Build Settings 确认场景列表里有 " + nextSceneName + "（如果是编辑器开着时改的，重启 Unity 编辑器再试）。");
        SceneManager.LoadScene(fallbackSceneName);
    }

    // ================= 以下为代码生成结算界面 =================

    private static Font LoadFont()
    {
        Font f = null;
        try { f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); } catch { }
        return f;
    }

    private Canvas BuildUI()
    {
        var canvasGO = new GameObject("FinishCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGO.transform.SetParent(transform, false);

        var canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        var scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        Font font = LoadFont();

        // 整体灰色遮罩（挡住后面的游戏画面，也挡住鼠标穿透）
        var dim = CreateImage("Dim", canvasGO.transform, dimColor, true);
        var dimRT = dim.rectTransform;
        dimRT.anchorMin = Vector2.zero;
        dimRT.anchorMax = Vector2.one;
        dimRT.offsetMin = Vector2.zero;
        dimRT.offsetMax = Vector2.zero;

        // 标题
        var title = CreateText("Title", canvasGO.transform, font, "恭喜通关！", 112, FontStyle.Bold, titleColor, TextAnchor.MiddleCenter);
        var tr = title.rectTransform;
        tr.anchorMin = tr.anchorMax = new Vector2(0.5f, 0.5f);
        tr.pivot = new Vector2(0.5f, 0.5f);
        tr.sizeDelta = new Vector2(1400f, 200f);
        tr.anchoredPosition = new Vector2(0f, 190f);

        // 副标题
        var sub = CreateText("Subtitle", canvasGO.transform, font, "感谢游玩 Magic Ball，下一关见！", 40, FontStyle.Normal, subtitleColor, TextAnchor.MiddleCenter);
        var sr = sub.rectTransform;
        sr.anchorMin = sr.anchorMax = new Vector2(0.5f, 0.5f);
        sr.pivot = new Vector2(0.5f, 0.5f);
        sr.sizeDelta = new Vector2(1400f, 80f);
        sr.anchoredPosition = new Vector2(0f, 70f);

        // 左：回到主菜单
        var menuBtn = CreateButton("MenuButton", canvasGO.transform, font, "回到主菜单", menuButtonColor, new Vector2(-260f, -130f), new Vector2(400f, 116f));
        menuBtn.onClick.AddListener(OnMenuButtonClicked);

        // 右：下一关
        var nextBtn = CreateButton("NextButton", canvasGO.transform, font, "下一关", nextButtonColor, new Vector2(260f, -130f), new Vector2(400f, 116f));
        nextBtn.onClick.AddListener(OnNextLevelButtonClicked);

        return canvas;
    }

    private static Image CreateImage(string name, Transform parent, Color color, bool raycastTarget)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);
        var img = go.GetComponent<Image>();
        img.color = color;
        img.raycastTarget = raycastTarget;
        return img;
    }

    private static Text CreateText(string name, Transform parent, Font font, string content, int fontSize, FontStyle style, Color color, TextAnchor alignment)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        go.transform.SetParent(parent, false);
        var text = go.GetComponent<Text>();
        text.font = font;
        text.text = content;
        text.fontSize = fontSize;
        text.fontStyle = style;
        text.color = color;
        text.alignment = alignment;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;
        return text;
    }

    private static Button CreateButton(string name, Transform parent, Font font, string label, Color baseColor, Vector2 position, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);

        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = position;
        rt.sizeDelta = size;

        var img = go.GetComponent<Image>();
        img.color = baseColor;
        img.raycastTarget = true;

        var btn = go.GetComponent<Button>();
        btn.targetGraphic = img;

        ColorBlock cb = ColorBlock.defaultColorBlock;
        cb.normalColor = Color.white;
        cb.highlightedColor = new Color(1f, 1f, 1f, 0.82f);
        cb.pressedColor = new Color(0.78f, 0.78f, 0.78f, 1f);
        cb.selectedColor = Color.white;
        cb.disabledColor = new Color(0.6f, 0.6f, 0.6f, 0.5f);
        cb.colorMultiplier = 1f;
        cb.fadeDuration = 0.08f;
        btn.colors = cb;

        Navigation nav = new Navigation();
        nav.mode = Navigation.Mode.None;
        btn.navigation = nav;

        var labelText = CreateText("Label", go.transform, font, label, 46, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
        var lr = labelText.rectTransform;
        lr.anchorMin = Vector2.zero;
        lr.anchorMax = Vector2.one;
        lr.offsetMin = Vector2.zero;
        lr.offsetMax = Vector2.zero;

        return btn;
    }
}
