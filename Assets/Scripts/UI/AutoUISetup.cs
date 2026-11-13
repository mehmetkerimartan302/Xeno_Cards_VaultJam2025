using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class AutoUISetup : MonoBehaviour
{
    public Sprite[] comicPanels;
    public AudioClip cinematicAudio;
    public AudioClip cinematicAudio2;

    [Header("Background Music")]
    public AudioClip menuMusic;
    public AudioClip stage1Music;
    public AudioClip stage2Music;

    [Header("Main Menu")]
    public Sprite mainMenuBackground;
    
    [Header("SFX Clips")]
    public AudioClip cardPlaceSfx;
    public AudioClip collisionSfx;
    public AudioClip augmentSfx;
    public AudioClip biomePlaceSfx;

    void Start()
    {
        SetupUI();
    }

    void SetupUI()
    {
        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("GameCanvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();
        }
        
        if (FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }
        
        SetupIntroUI(canvas);
        SetupHandUI(canvas);
        SetupPhaseText(canvas);
        SetupTimer(canvas);
        SetupStageIndicator(canvas);
        SetupInputTutorial(canvas);

        GameStyle.ApplyFontToChildren(canvas.gameObject);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.menuMusic = menuMusic;
            GameManager.Instance.stage1Music = stage1Music;
            GameManager.Instance.stage2Music = stage2Music;
            
            GameManager.Instance.cardPlaceSfx = cardPlaceSfx;
            GameManager.Instance.collisionSfx = collisionSfx;
            GameManager.Instance.augmentSfx = augmentSfx;
            GameManager.Instance.biomePlaceSfx = biomePlaceSfx;
            
            GameManager.Instance.UpdateMusic(); 
        }
    }

    void SetupHandUI(Canvas canvas)
    {
        if (FindAnyObjectByType<SimpleHandUI>() != null)
        {
            Debug.Log("SimpleHandUI zaten var, atlanıyor.");
            return;
        }
        
        GameObject handPanel = new GameObject("HandPanel");
        handPanel.transform.SetParent(canvas.transform);
        
        RectTransform rt = handPanel.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0, 0);
        rt.anchorMax = new Vector2(1, 0);
        rt.pivot = new Vector2(0.5f, 0);
        rt.anchoredPosition = new Vector2(0, 20);
        rt.sizeDelta = new Vector2(0, 160);
        
        Image bg = handPanel.AddComponent<Image>();
        bg.color = new Color(0.02f, 0.04f, 0.07f, 0.35f);
        
        GameObject cardContainer = new GameObject("CardContainer");
        cardContainer.transform.SetParent(handPanel.transform);
        
        RectTransform containerRt = cardContainer.AddComponent<RectTransform>();
        containerRt.anchorMin = new Vector2(0.5f, 0.5f);
        containerRt.anchorMax = new Vector2(0.5f, 0.5f);
        containerRt.pivot = new Vector2(0.5f, 0.5f);
        containerRt.anchoredPosition = Vector2.zero;
        containerRt.sizeDelta = new Vector2(600, 140);
        
        SimpleHandUI handUI = handPanel.AddComponent<SimpleHandUI>();
        handUI.cardContainer = cardContainer.transform;
        
        Debug.Log("UI kurulumu tamamlandı!");
    }

    void SetupIntroUI(Canvas canvas)
    {
        if (FindAnyObjectByType<IntroManager>() != null) return;
        
        GameObject introObj = new GameObject("IntroManager");
        IntroManager intro = introObj.AddComponent<IntroManager>();
        
        GameObject menuPanel = new GameObject("MainMenuPanel");
        menuPanel.transform.SetParent(canvas.transform, false);
        RectTransform menuRt = menuPanel.AddComponent<RectTransform>();
        menuRt.anchorMin = Vector2.zero; menuRt.anchorMax = Vector2.one; menuRt.sizeDelta = Vector2.zero;
        Image menuBg = menuPanel.AddComponent<Image>();
        
        if (mainMenuBackground != null)
        {
            menuBg.sprite = mainMenuBackground;
            menuBg.color = Color.white;
        }
        else
        {
            menuBg.color = new Color(0.1f, 0.1f, 0.15f, 1f);
        }

        
        // Dark column behind the menu so text stays readable over the bright space art.
        GameObject columnObj = new GameObject("MenuColumn");
        columnObj.transform.SetParent(menuPanel.transform, false);
        RectTransform columnRt = columnObj.AddComponent<RectTransform>();
        columnRt.anchorMin = new Vector2(0, 0);
        columnRt.anchorMax = new Vector2(0, 1);
        columnRt.pivot = new Vector2(0, 0.5f);
        columnRt.sizeDelta = new Vector2(620, 0);
        Image columnImg = columnObj.AddComponent<Image>();
        columnImg.color = new Color(0.03f, 0.06f, 0.09f, 0.8f);
        columnImg.raycastTarget = false;

        GameObject accentLine = new GameObject("AccentLine");
        accentLine.transform.SetParent(columnObj.transform, false);
        RectTransform lineRt = accentLine.AddComponent<RectTransform>();
        lineRt.anchorMin = new Vector2(1, 0);
        lineRt.anchorMax = new Vector2(1, 1);
        lineRt.pivot = new Vector2(1, 0.5f);
        lineRt.sizeDelta = new Vector2(3, 0);
        Image lineImg = accentLine.AddComponent<Image>();
        lineImg.color = GameStyle.AccentSoft;
        lineImg.raycastTarget = false;

        GameObject titleObj = new GameObject("TitleText");
        titleObj.transform.SetParent(menuPanel.transform, false);
        TMPro.TextMeshProUGUI titleText = titleObj.AddComponent<TMPro.TextMeshProUGUI>();
        titleText.font = GameStyle.TitleFont;
        titleText.text = "XENO\nCARDS";
        titleText.fontSize = 150;
        titleText.lineSpacing = -28;
        titleText.characterSpacing = 6;
        titleText.color = GameStyle.Accent;
        titleText.alignment = TMPro.TextAlignmentOptions.BottomLeft;

        RectTransform titleRt = titleObj.GetComponent<RectTransform>();
        titleRt.anchorMin = new Vector2(0, 0.5f);
        titleRt.anchorMax = new Vector2(0, 0.5f);
        titleRt.pivot = new Vector2(0, 0);
        titleRt.anchoredPosition = new Vector2(100, 70);
        titleRt.sizeDelta = new Vector2(500, 330);

        GameObject subtitleObj = new GameObject("SubtitleText");
        subtitleObj.transform.SetParent(menuPanel.transform, false);
        TMPro.TextMeshProUGUI subtitle = subtitleObj.AddComponent<TMPro.TextMeshProUGUI>();
        subtitle.text = "ONE HAND. TEN MINUTES. SAVE THE EARTH.";
        subtitle.fontSize = 24;
        subtitle.characterSpacing = 4;
        subtitle.color = GameStyle.TextLight;
        subtitle.alignment = TMPro.TextAlignmentOptions.TopLeft;
        RectTransform subtitleRt = subtitleObj.GetComponent<RectTransform>();
        subtitleRt.anchorMin = new Vector2(0, 0.5f);
        subtitleRt.anchorMax = new Vector2(0, 0.5f);
        subtitleRt.pivot = new Vector2(0, 1);
        subtitleRt.anchoredPosition = new Vector2(106, 50);
        subtitleRt.sizeDelta = new Vector2(500, 40);


        float buttonSpacing = 84f;
        Vector2 buttonSize = new Vector2(360, 64);
        float startX = 100f;
        float startY = -60f;

        GameObject startBtnObj = CreateButton(menuPanel.transform, "StartButton", "START GAME", new Vector2(startX, startY));
        StyleButton(startBtnObj, buttonSize, true);
        
        Button startBtn = startBtnObj.GetComponent<Button>();
        startBtn.onClick.AddListener(() => IntroManager.Instance.StartGameClicked());
        
        GameObject settingsBtnObj = CreateButton(menuPanel.transform, "SettingsButton", "SETTINGS", new Vector2(startX, startY - buttonSpacing));
        StyleButton(settingsBtnObj, buttonSize, true);

        Button settingsBtn = settingsBtnObj.GetComponent<Button>();
        settingsBtn.onClick.AddListener(() => IntroManager.Instance.OpenSettings());
        
        GameObject quitBtnObj = CreateButton(menuPanel.transform, "QuitButton", "QUIT", new Vector2(startX, startY - buttonSpacing * 2));
        StyleButton(quitBtnObj, buttonSize, true);

        Button quitBtn = quitBtnObj.GetComponent<Button>();
        quitBtn.onClick.AddListener(() => IntroManager.Instance.QuitGame());
        
        // A browser tab can't be closed by the game, so there is nothing for Quit to do on the web.
        if (Application.platform == RuntimePlatform.WebGLPlayer)
            quitBtnObj.SetActive(false);
        
        GameObject settingsPanel = new GameObject("SettingsPanel");
        settingsPanel.transform.SetParent(canvas.transform, false);
        intro.settingsPanel = settingsPanel;
        
        RectTransform settingsRtP = settingsPanel.AddComponent<RectTransform>();
        settingsRtP.sizeDelta = new Vector2(560, 440); 
        settingsRtP.anchoredPosition = Vector2.zero;
        
        Image settingsBg = settingsPanel.AddComponent<Image>();
        settingsBg.color = GameStyle.PanelColor;
        AddFrame(settingsPanel, 3f);

        SetupSettingsContent(settingsPanel, intro);
        
        settingsPanel.SetActive(false);

        GameObject cinematicPanel = new GameObject("CinematicPanel");
        cinematicPanel.transform.SetParent(canvas.transform, false);
        RectTransform cinRt = cinematicPanel.AddComponent<RectTransform>();
        cinRt.anchorMin = Vector2.zero; cinRt.anchorMax = Vector2.one; cinRt.sizeDelta = Vector2.zero;
        Image cinBg = cinematicPanel.AddComponent<Image>();
        cinBg.color = Color.white;
        cinematicPanel.AddComponent<Mask>();
        
        GameObject comicObj = new GameObject("ComicStrip");
        comicObj.transform.SetParent(cinematicPanel.transform, false);
        RectTransform comicRt = comicObj.AddComponent<RectTransform>();
        comicRt.anchorMin = Vector2.zero; comicRt.anchorMax = Vector2.one;
        comicRt.sizeDelta = Vector2.zero;
        comicRt.anchoredPosition = Vector2.zero;
        Image comicImg = comicObj.AddComponent<Image>();
        comicImg.color = Color.white;
        comicImg.preserveAspect = true;
        
        intro.comicPanels = comicPanels;
        intro.cinematicAudio = cinematicAudio;
        intro.cinematicAudio2 = cinematicAudio2;
        
        GameObject skipBtnObj = CreateButton(cinematicPanel.transform, "SkipButton", "SKIP >>", Vector2.zero);
        RectTransform skipRt = skipBtnObj.GetComponent<RectTransform>();
        skipRt.anchorMin = Vector2.zero;
        skipRt.anchorMax = Vector2.zero;
        skipRt.pivot = Vector2.zero;
        skipRt.anchoredPosition = new Vector2(40, 40);
        StyleButton(skipBtnObj, new Vector2(140, 45));
        
        intro.skipButton = skipBtnObj.GetComponent<Button>();
        cinematicPanel.SetActive(false);
        
        GameObject fadeObj = new GameObject("FadeOverlay");
        fadeObj.transform.SetParent(canvas.transform, false);
        RectTransform fadeRt = fadeObj.AddComponent<RectTransform>();
        fadeRt.anchorMin = Vector2.zero; fadeRt.anchorMax = Vector2.one; fadeRt.sizeDelta = Vector2.zero;
        Image fadeImg = fadeObj.AddComponent<Image>();
        fadeImg.color = Color.black;
        fadeImg.raycastTarget = false;
        CanvasGroup fadeGroup = fadeObj.AddComponent<CanvasGroup>();
        
        intro.mainMenuPanel = menuPanel;
        intro.cinematicPanel = cinematicPanel;
        intro.comicStrip = comicRt;
        intro.fadeOverlay = fadeGroup;

        SetupPauseMenu(canvas);
    }

    void SetupPauseMenu(Canvas canvas)
    {
        GameObject pausePanel = new GameObject("PausePanel");
        pausePanel.transform.SetParent(canvas.transform, false);
        
        RectTransform rt = pausePanel.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.sizeDelta = Vector2.zero;
        
        Image bg = pausePanel.AddComponent<Image>();
        bg.color = new Color(0.01f, 0.02f, 0.04f, 0.78f);
        
        
        GameObject content = new GameObject("Content");
        content.transform.SetParent(pausePanel.transform, false);
        RectTransform contentRt = content.AddComponent<RectTransform>();
        contentRt.sizeDelta = new Vector2(560, 620);
        Image contentBg = content.AddComponent<Image>();
        contentBg.color = GameStyle.PanelColor;
        AddFrame(content, 3f);

        
        SetupSettingsContent(content, IntroManager.Instance, false, "PAUSED", 250f); 
        
        
        GameObject tutorialBtnObj = CreateButton(content.transform, "TutorialButton", "HOW TO PLAY", new Vector2(0, -120));
        StyleButton(tutorialBtnObj, new Vector2(360, 58));
        
        
        GameObject menuBtnObj = CreateButton(content.transform, "MainMenuButton", "RETURN TO MAIN MENU", new Vector2(0, -200));
        StyleButton(menuBtnObj, new Vector2(360, 58));
        menuBtnObj.GetComponent<Button>().onClick.AddListener(() => GameManager.Instance.ReturnToMainMenu());
        
        
        GameObject resumeBtnObj = CreateButton(content.transform, "ResumeButton", "RESUME", new Vector2(0, -40));
        StyleButton(resumeBtnObj, new Vector2(360, 58));
        resumeBtnObj.GetComponent<Button>().onClick.AddListener(() => GameManager.Instance.TogglePause());
        
        

        
        GameObject tutorialPanel = new GameObject("TutorialPanel");
        tutorialPanel.transform.SetParent(pausePanel.transform, false);
        RectTransform tutRt = tutorialPanel.AddComponent<RectTransform>();
        tutRt.sizeDelta = new Vector2(760, 720);
        Image tutBg = tutorialPanel.AddComponent<Image>();
        tutBg.color = new Color(GameStyle.PanelColor.r, GameStyle.PanelColor.g, GameStyle.PanelColor.b, 1f);
        AddFrame(tutorialPanel, 3f);

        CreatePanelTitle(tutorialPanel, "HOW TO PLAY", 300f);

        CreateTutorialStep(tutorialPanel, 1, "BIOMES", "Place 3 terrain tiles. Each one boosts (or weakens) the unit standing on it.", GameStyle.BiomeFrame, 190f);
        CreateTutorialStep(tutorialPanel, 2, "CHARACTERS", "Put a unit on every biome. Home biome gives a bonus, weak biome costs -2 ATK.", GameStyle.CharacterFrame, 80f);
        CreateTutorialStep(tutorialPanel, 3, "SPELL", "Drop it on a card: hit an alien, heal an ally or steal power. Or skip.", GameStyle.SpellFrame, -30f);
        CreateTutorialStep(tutorialPanel, 4, "COMBAT", "Facing units clash lane by lane. Win more lanes to win the round.", GameStyle.Accent, -140f);

        GameObject tipObj = new GameObject("Tip");
        tipObj.transform.SetParent(tutorialPanel.transform, false);
        TMPro.TextMeshProUGUI tip = tipObj.AddComponent<TMPro.TextMeshProUGUI>();
        tip.text = "Left click any card for details   |   Right click to take a card back";
        tip.fontSize = 20;
        tip.color = GameStyle.TextMuted;
        tip.alignment = TMPro.TextAlignmentOptions.Center;
        RectTransform tipRt = tipObj.GetComponent<RectTransform>();
        tipRt.anchoredPosition = new Vector2(0, -228);
        tipRt.sizeDelta = new Vector2(680, 30);

        tutorialPanel.SetActive(false);
        tutorialBtnObj.GetComponent<Button>().onClick.AddListener(() =>
        {
            content.SetActive(false);
            tutorialPanel.SetActive(true);
        });

        GameObject closeTutBtn = CreateButton(tutorialPanel.transform, "CloseTut", "GOT IT", new Vector2(0, -295));
        StyleButton(closeTutBtn, new Vector2(240, 56));
        closeTutBtn.GetComponent<Button>().onClick.AddListener(() =>
        {
            tutorialPanel.SetActive(false);
            content.SetActive(true);
        });

        pausePanel.SetActive(false);
        if (GameManager.Instance != null) GameManager.Instance.pausePanel = pausePanel;
    }

    void StyleButton(GameObject btnObj, Vector2 size, bool leftAlign = false)
    {
        RectTransform rt = btnObj.GetComponent<RectTransform>();
        rt.sizeDelta = size;
        
        if (leftAlign)
        {
            rt.anchorMin = new Vector2(0, 0.5f);
            rt.anchorMax = new Vector2(0, 0.5f);
            rt.pivot = new Vector2(0, 0.5f);
        }
        
        Image img = btnObj.GetComponent<Image>();
        if (img == null) img = btnObj.AddComponent<Image>();
        img.color = Color.white;
        AddFrame(btnObj, 1f);
        
        // Solid accent stripe on the left edge gives the flat buttons a sci-fi console look.
        GameObject stripe = new GameObject("Stripe");
        stripe.transform.SetParent(btnObj.transform, false);
        Image stripeImg = stripe.AddComponent<Image>();
        stripeImg.color = GameStyle.Accent;
        stripeImg.raycastTarget = false;
        RectTransform stripeRt = stripe.GetComponent<RectTransform>();
        stripeRt.anchorMin = new Vector2(0, 0);
        stripeRt.anchorMax = new Vector2(0, 1);
        stripeRt.pivot = new Vector2(0, 0.5f);
        stripeRt.sizeDelta = new Vector2(4, -24);

        Button button = btnObj.GetComponent<Button>();
        if (button != null)
        {
            ColorBlock colors = button.colors;
            colors.normalColor = GameStyle.PanelColor;
            colors.highlightedColor = new Color(0.1f, 0.3f, 0.34f, 0.97f);
            colors.pressedColor = new Color(0.16f, 0.48f, 0.48f, 1f);
            colors.selectedColor = GameStyle.PanelColor;
            button.colors = colors;
        }

        
        TMPro.TextMeshProUGUI tmp = btnObj.GetComponentInChildren<TMPro.TextMeshProUGUI>();
        if (tmp == null)
        {
            Text oldText = btnObj.GetComponentInChildren<Text>();
            string content = oldText != null ? oldText.text : "BUTTON";
            if (oldText != null) Destroy(oldText.gameObject);
            
            GameObject txtObj = new GameObject("TextTMP");
            txtObj.transform.SetParent(btnObj.transform, false);
            tmp = txtObj.AddComponent<TMPro.TextMeshProUGUI>();
            tmp.text = content;
            RectTransform txtRt = txtObj.GetComponent<RectTransform>();
            txtRt.anchorMin = Vector2.zero; txtRt.anchorMax = Vector2.one; txtRt.sizeDelta = Vector2.zero;
        }

        tmp.font = GameStyle.UIFont;
        tmp.fontSize = 26;
        tmp.characterSpacing = 4;
        tmp.fontStyle = TMPro.FontStyles.Normal;
        tmp.alignment = leftAlign ? TMPro.TextAlignmentOptions.Left : TMPro.TextAlignmentOptions.Center;
        if (leftAlign)
        {
            tmp.margin = new Vector4(20, 0, 0, 0); 
            rt.pivot = new Vector2(0, 0.5f);
        }
        tmp.color = GameStyle.Accent;
    }

    void AddFrame(GameObject target, float thickness)
    {
        GameStyle.StylePanel(target, Mathf.Max(2f, thickness));
    }

    void SetupSettingsContent(GameObject panel, IntroManager intro, bool showCloseButton = true, string title = "SETTINGS", float topY = 170f)
    {
        CreatePanelTitle(panel, title, topY);

        CreateLabeledSlider(panel, "MusicSlider", "MUSIC", new Vector2(0, topY - 90), (val) => intro.SetMusicVolume(val), PlayerPrefs.GetFloat("MusicVolume", 1f), intro, true);
        CreateLabeledSlider(panel, "SFXSlider", "EFFECTS", new Vector2(0, topY - 180), (val) => intro.SetSFXVolume(val), PlayerPrefs.GetFloat("SFXVolume", 1f), intro, false);

        if (showCloseButton)
        {
            GameObject closeBtnObj = CreateButton(panel.transform, "CloseButton", "CLOSE", new Vector2(0, topY - 300));
            StyleButton(closeBtnObj, new Vector2(240, 56));
            Button closeBtn = closeBtnObj.GetComponent<Button>();
            closeBtn.onClick.AddListener(() => intro.CloseSettings());
        }
    }

    void CreateTutorialStep(GameObject panel, int number, string heading, string body, Color color, float y)
    {
        GameObject badge = new GameObject("StepBadge" + number);
        badge.transform.SetParent(panel.transform, false);
        Image badgeImg = badge.AddComponent<Image>();
        badgeImg.color = new Color(color.r, color.g, color.b, 0.18f);
        Outline badgeRim = badge.AddComponent<Outline>();
        badgeRim.effectColor = color;
        badgeRim.effectDistance = new Vector2(2, -2);
        RectTransform badgeRt = badge.GetComponent<RectTransform>();
        badgeRt.anchoredPosition = new Vector2(-300, y);
        badgeRt.sizeDelta = new Vector2(60, 60);
        
        GameObject numObj = new GameObject("Number");
        numObj.transform.SetParent(badge.transform, false);
        TMPro.TextMeshProUGUI num = numObj.AddComponent<TMPro.TextMeshProUGUI>();
        num.font = GameStyle.TitleFont;
        num.text = number.ToString();
        num.fontSize = 36;
        num.color = color;
        num.alignment = TMPro.TextAlignmentOptions.Center;
        RectTransform numRt = numObj.GetComponent<RectTransform>();
        numRt.anchorMin = Vector2.zero; numRt.anchorMax = Vector2.one; numRt.sizeDelta = Vector2.zero;
        
        GameObject textObj = new GameObject("StepText" + number);
        textObj.transform.SetParent(panel.transform, false);
        TMPro.TextMeshProUGUI text = textObj.AddComponent<TMPro.TextMeshProUGUI>();
        text.font = GameStyle.UIFont;
        text.text = $"<size=120%><color=#{ColorUtility.ToHtmlStringRGB(color)}>{heading}</color></size>\n{body}";
        text.fontSize = 22;
        text.lineSpacing = 4;
        text.color = GameStyle.TextLight;
        text.alignment = TMPro.TextAlignmentOptions.MidlineLeft;
        RectTransform textRt = textObj.GetComponent<RectTransform>();
        textRt.anchoredPosition = new Vector2(48, y);
        textRt.sizeDelta = new Vector2(560, 96);
    }

    void CreatePanelTitle(GameObject panel, string title, float y)
    {
        GameObject titleObj = new GameObject("PanelTitle");
        titleObj.transform.SetParent(panel.transform, false);
        TMPro.TextMeshProUGUI text = titleObj.AddComponent<TMPro.TextMeshProUGUI>();
        text.font = GameStyle.TitleFont;
        text.text = title;
        text.fontSize = 48;
        text.characterSpacing = 6;
        text.color = GameStyle.Accent;
        text.alignment = TMPro.TextAlignmentOptions.Center;
        RectTransform rt = titleObj.GetComponent<RectTransform>();
        rt.anchoredPosition = new Vector2(0, y);
        rt.sizeDelta = new Vector2(440, 64);

        GameObject rule = new GameObject("TitleRule");
        rule.transform.SetParent(panel.transform, false);
        Image ruleImg = rule.AddComponent<Image>();
        ruleImg.color = GameStyle.AccentSoft;
        ruleImg.raycastTarget = false;
        RectTransform ruleRt = rule.GetComponent<RectTransform>();
        ruleRt.anchoredPosition = new Vector2(0, y - 40);
        ruleRt.sizeDelta = new Vector2(400, 2);
    }

    void CreateLabeledSlider(GameObject panel, string name, string labelText, Vector2 pos, UnityEngine.Events.UnityAction<float> onValueChanged, float initialValue, IntroManager intro, bool isMusic)
    {
        const float width = 400f;

        GameObject labelObj = new GameObject(name + "Label");
        labelObj.transform.SetParent(panel.transform, false);
        TMPro.TextMeshProUGUI label = labelObj.AddComponent<TMPro.TextMeshProUGUI>();
        label.text = labelText;
        label.fontSize = 24;
        label.characterSpacing = 4;
        label.alignment = TMPro.TextAlignmentOptions.Left;
        label.color = GameStyle.TextLight;
        RectTransform labelRt = labelObj.GetComponent<RectTransform>();
        labelRt.anchoredPosition = pos + new Vector2(0, 30);
        labelRt.sizeDelta = new Vector2(width, 34);

        GameObject valueObj = new GameObject(name + "Value");
        valueObj.transform.SetParent(panel.transform, false);
        TMPro.TextMeshProUGUI valueText = valueObj.AddComponent<TMPro.TextMeshProUGUI>();
        valueText.fontSize = 24;
        valueText.alignment = TMPro.TextAlignmentOptions.Right;
        valueText.color = GameStyle.Accent;
        valueText.text = Mathf.RoundToInt(initialValue * 100) + "%";
        RectTransform valueRt = valueObj.GetComponent<RectTransform>();
        valueRt.anchoredPosition = pos + new Vector2(0, 30);
        valueRt.sizeDelta = new Vector2(width, 34);

        GameObject sliderObj = new GameObject(name);
        sliderObj.transform.SetParent(panel.transform, false);
        Slider slider = sliderObj.AddComponent<Slider>();
        if (isMusic) intro.musicSlider = slider;
        else intro.sfxSlider = slider;

        RectTransform sliderRt = sliderObj.GetComponent<RectTransform>();
        sliderRt.sizeDelta = new Vector2(width, 10);
        sliderRt.anchoredPosition = pos;

        GameObject bg = new GameObject("Background");
        bg.transform.SetParent(sliderObj.transform, false);
        Image bgImg = bg.AddComponent<Image>();
        bgImg.color = new Color(0.1f, 0.17f, 0.22f, 1f);
        RectTransform bgRt = bg.GetComponent<RectTransform>();
        bgRt.anchorMin = Vector2.zero; bgRt.anchorMax = Vector2.one; bgRt.sizeDelta = Vector2.zero;

        GameObject fillArea = new GameObject("Fill Area");
        fillArea.transform.SetParent(sliderObj.transform, false);
        RectTransform faRt = fillArea.AddComponent<RectTransform>();
        faRt.anchorMin = Vector2.zero; faRt.anchorMax = Vector2.one; faRt.sizeDelta = Vector2.zero;

        GameObject fill = new GameObject("Fill");
        fill.transform.SetParent(fillArea.transform, false);
        Image fillImg = fill.AddComponent<Image>();
        fillImg.color = GameStyle.Accent;
        RectTransform fRt = fill.GetComponent<RectTransform>();
        fRt.sizeDelta = Vector2.zero;
        slider.fillRect = fRt;

        GameObject handleArea = new GameObject("Handle Area");
        handleArea.transform.SetParent(sliderObj.transform, false);
        RectTransform haRt = handleArea.AddComponent<RectTransform>();
        haRt.anchorMin = Vector2.zero; haRt.anchorMax = Vector2.one; haRt.sizeDelta = new Vector2(-14, 0);

        GameObject handle = new GameObject("Handle");
        handle.transform.SetParent(handleArea.transform, false);
        Image hImg = handle.AddComponent<Image>();
        hImg.color = Color.white;
        Outline hRim = handle.AddComponent<Outline>();
        hRim.effectColor = GameStyle.Accent;
        hRim.effectDistance = new Vector2(2, -2);
        RectTransform hRt = handle.GetComponent<RectTransform>();
        hRt.sizeDelta = new Vector2(14, 26);
        slider.handleRect = hRt;
        slider.targetGraphic = hImg;

        slider.value = initialValue;
        slider.onValueChanged.AddListener(onValueChanged);
        slider.onValueChanged.AddListener(v => valueText.text = Mathf.RoundToInt(v * 100) + "%");
    }

    GameObject CreateButton(Transform parent, string name, string label, Vector2 pos)
    {
        GameObject btnObj = new GameObject(name);
        btnObj.transform.SetParent(parent, false);
        RectTransform rt = btnObj.AddComponent<RectTransform>();
        rt.sizeDelta = new Vector2(200, 50);
        rt.anchoredPosition = pos;
        
        Image img = btnObj.AddComponent<Image>();
        img.color = new Color(0.3f, 0.3f, 0.4f);
        Button btn = btnObj.AddComponent<Button>();
        
        GameObject txtObj = new GameObject("Text");
        txtObj.transform.SetParent(btnObj.transform, false);
        Text t = txtObj.AddComponent<Text>();
        t.text = label;
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.alignment = TextAnchor.MiddleCenter;
        t.color = Color.white;
        RectTransform txtRt = txtObj.GetComponent<RectTransform>();
        txtRt.anchorMin = Vector2.zero; txtRt.anchorMax = Vector2.one; txtRt.sizeDelta = Vector2.zero;
        
        return btnObj;
    }

    void SetupPhaseText(Canvas canvas)
    {
        if (FindAnyObjectByType<PhaseTextUpdater>() != null) return;
        
        GameObject phaseObj = new GameObject("PhaseText");
        phaseObj.transform.SetParent(canvas.transform, false);
        
        RectTransform rt = phaseObj.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1);
        rt.anchorMax = new Vector2(0.5f, 1);
        rt.pivot = new Vector2(0.5f, 1);
        rt.anchoredPosition = new Vector2(0, -20);
        rt.sizeDelta = new Vector2(560, 56);

        Image banner = phaseObj.AddComponent<Image>();
        banner.color = GameStyle.PanelColor;
        banner.raycastTarget = false;
        AddFrame(phaseObj, 2f);

        GameObject labelObj = new GameObject("Label");
        labelObj.transform.SetParent(phaseObj.transform, false);
        RectTransform labelRt = labelObj.AddComponent<RectTransform>();
        labelRt.anchorMin = Vector2.zero; labelRt.anchorMax = Vector2.one; labelRt.sizeDelta = Vector2.zero;
        TMPro.TextMeshProUGUI text = labelObj.AddComponent<TMPro.TextMeshProUGUI>();
        text.fontSize = 30;
        text.fontStyle = TMPro.FontStyles.Bold;
        text.alignment = TMPro.TextAlignmentOptions.Center;
        text.color = Color.white;
        text.raycastTarget = false;

        phaseObj.AddComponent<PhaseTextUpdater>();
    }

    // Framed HUD panel with an accent stripe, anchored to a screen corner.
    GameObject CreateHudPanel(Canvas canvas, string name, Vector2 corner, Vector2 size, Vector2 offset, Color stripeColor)
    {
        GameObject panel = new GameObject(name);
        panel.transform.SetParent(canvas.transform, false);

        RectTransform rt = panel.AddComponent<RectTransform>();
        rt.anchorMin = corner;
        rt.anchorMax = corner;
        rt.pivot = corner;
        rt.anchoredPosition = offset;
        rt.sizeDelta = size;

        Image bg = panel.AddComponent<Image>();
        bg.color = new Color(GameStyle.PanelColor.r, GameStyle.PanelColor.g, GameStyle.PanelColor.b, 0.85f);
        bg.raycastTarget = false;
        AddFrame(panel, 1f);

        GameObject stripe = new GameObject("Stripe");
        stripe.transform.SetParent(panel.transform, false);
        Image stripeImg = stripe.AddComponent<Image>();
        stripeImg.color = stripeColor;
        stripeImg.raycastTarget = false;
        RectTransform stripeRt = stripe.GetComponent<RectTransform>();
        stripeRt.anchorMin = new Vector2(corner.x, 0);
        stripeRt.anchorMax = new Vector2(corner.x, 1);
        stripeRt.pivot = new Vector2(corner.x, 0.5f);
        stripeRt.sizeDelta = new Vector2(4, -24);

        return panel;
    }

    TMPro.TextMeshProUGUI CreateHudText(GameObject panel, string name, float fontSize, Color color, TMPro.TextAlignmentOptions alignment, float top, float height)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(panel.transform, false);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(1, 1);
        rt.pivot = new Vector2(0.5f, 1);
        rt.anchoredPosition = new Vector2(0, -top);
        rt.sizeDelta = new Vector2(-40, height);

        TMPro.TextMeshProUGUI text = obj.AddComponent<TMPro.TextMeshProUGUI>();
        text.font = GameStyle.UIFont;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = alignment;
        text.textWrappingMode = TMPro.TextWrappingModes.NoWrap;
        text.raycastTarget = false;
        return text;
    }

    void SetupTimer(Canvas canvas)
    {
        if (FindAnyObjectByType<GameTimer>() != null) return;

        GameObject timerObj = CreateHudPanel(canvas, "GameTimer", new Vector2(1, 1), new Vector2(230, 96), new Vector2(-24, -24), GameStyle.Danger);

        TMPro.TextMeshProUGUI label = CreateHudText(timerObj, "Label", 17, GameStyle.Danger, TMPro.TextAlignmentOptions.Right, 10, 24);
        label.text = "LASER IMPACT IN";
        label.characterSpacing = 4;

        TMPro.TextMeshProUGUI timerText = CreateHudText(timerObj, "Time", 52, Color.white, TMPro.TextAlignmentOptions.Right, 30, 60);
        timerText.text = "10:00";

        GameTimer timer = timerObj.AddComponent<GameTimer>();
        timer.timerText = timerText;
        timer.totalTime = 600f;

        timerObj.SetActive(false);
    }

    void SetupStageIndicator(Canvas canvas)
    {
        GameObject stageObj = CreateHudPanel(canvas, "StageIndicator", new Vector2(0, 1), new Vector2(320, 96), new Vector2(24, -24), GameStyle.Accent);

        TMPro.TextMeshProUGUI stageText = CreateHudText(stageObj, "StageText", 17, GameStyle.TextMuted, TMPro.TextAlignmentOptions.Left, 10, 24);
        stageText.characterSpacing = 4;
        stageText.text = "STAGE 1  |  BEST OF 3";

        TMPro.TextMeshProUGUI scoreText = CreateHudText(stageObj, "ScoreText", 42, GameStyle.TextLight, TMPro.TextAlignmentOptions.Left, 32, 56);
        scoreText.text = "YOU 0 : 0 ALIEN";

        stageObj.AddComponent<StageIndicator>();
        stageObj.SetActive(false);
    }

    void SetupInputTutorial(Canvas canvas)
    {
        GameObject tutObj = CreateHudPanel(canvas, "InputTutorial", new Vector2(0, 1), new Vector2(320, 140), new Vector2(24, -136), GameStyle.CharacterFrame);
        tutObj.AddComponent<CanvasGroup>();

        TMPro.TextMeshProUGUI tmp = CreateHudText(tutObj, "Text", 20, GameStyle.TextLight, TMPro.TextAlignmentOptions.TopLeft, 12, 120);
        tmp.lineSpacing = 6;

        tutObj.AddComponent<InputTutorial>();
        tutObj.SetActive(false);
    }
}

public class PhaseTextUpdater : MonoBehaviour
{
    private TMPro.TextMeshProUGUI text;

    void Start()
    {
        text = GetComponentInChildren<TMPro.TextMeshProUGUI>();
        text.text = "";
        gameObject.SetActive(false);
        
        if (GameManager.Instance != null)
        {
            GameManager.Instance.onPhaseChanged.AddListener(UpdateText);
        }
    }
    
    public void ShowText()
    {
        gameObject.SetActive(true);
    }

    void UpdateText(GamePhase phase)
    {
        if (text == null) return;
        
        switch (phase)
        {
            case GamePhase.Dealing:
                text.text = "THE ALIEN IS PLAYING...";
                text.color = GameStyle.TextLight;
                break;
            case GamePhase.PlacingBiomes:
                text.text = "PLACE BIOME CARDS";
                text.color = GameStyle.BiomeFrame;
                break;
            case GamePhase.PlacingCharacters:
                text.text = "PLACE CHARACTER CARDS";
                text.color = GameStyle.CharacterFrame;
                break;
            case GamePhase.CastingSpells:
                text.text = "CAST A SPELL";
                text.color = GameStyle.SpellFrame;
                break;
            case GamePhase.Combat:
                text.text = "COMBAT!";
                text.color = GameStyle.Danger;
                break;
            case GamePhase.RoundEnd:
                text.text = "ROUND OVER";
                text.color = GameStyle.Accent;
                break;
            case GamePhase.GameOver:
                text.text = "GAME OVER";
                text.color = GameStyle.AttackColor;
                break;
            default:
                text.text = phase.ToString();
                text.color = Color.white;
                break;
        }
    }
}

public class StageIndicator : MonoBehaviour
{
    private TMPro.TextMeshProUGUI stageText;
    private TMPro.TextMeshProUGUI scoreText;

    void Awake()
    {
        foreach (var text in GetComponentsInChildren<TMPro.TextMeshProUGUI>(true))
        {
            if (text.name == "StageText") stageText = text;
            if (text.name == "ScoreText") scoreText = text;
        }
    }

    void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.onStageChanged.AddListener(OnStageChanged);
            GameManager.Instance.onRoundStart.AddListener(OnRoundStart);
            GameManager.Instance.onPhaseChanged.AddListener(OnPhaseChanged);
        }
    }

    void OnPhaseChanged(GamePhase phase)
    {
        if (phase == GamePhase.RoundEnd || phase == GamePhase.GameOver)
            UpdateDisplay();
    }

    public void Show()
    {
        gameObject.SetActive(true);
        UpdateDisplay();
    }

    void OnStageChanged(GameStage stage)
    {
        UpdateDisplay();
    }

    void OnRoundStart(int round)
    {
        UpdateDisplay();
    }

    void UpdateDisplay()
    {
        if (GameManager.Instance == null || scoreText == null) return;

        bool stageOne = GameManager.Instance.currentStage == GameStage.Stage1;
        
        Transform stripe = transform.Find("Stripe");
        if (stripe != null)
            stripe.GetComponent<UnityEngine.UI.Image>().color = stageOne ? GameStyle.Accent : GameStyle.SpellFrame;
        if (stageText != null)
            stageText.text = (stageOne ? "STAGE 1" : "STAGE 2") + "  |  " + (stageOne ? "BEST OF 3" : "BEST OF 5");

        string you = ColorUtility.ToHtmlStringRGB(GameStyle.Accent);
        string alien = ColorUtility.ToHtmlStringRGB(GameStyle.Danger);
        scoreText.text = $"<size=60%>YOU</size> <color=#{you}>{GameManager.Instance.playerScore}</color>" +
                         $"<size=60%>  :  </size><color=#{alien}>{GameManager.Instance.enemyScore}</color> <size=60%>ALIEN</size>";
    }
}

public class InputTutorial : MonoBehaviour
{
    private TMPro.TextMeshProUGUI text;
    private CanvasGroup group;
    private bool leftClicked = false;
    private bool rightClicked = false;
    private bool isDone = false;
    private float shownTime;

    void Start()
    {
        text = GetComponentInChildren<TMPro.TextMeshProUGUI>();
        group = GetComponent<CanvasGroup>();
        text.text = $"<color=#{ColorUtility.ToHtmlStringRGB(GameStyle.Accent)}>CONTROLS</color>\n" +
                    "Drag a card onto a glowing tile\n" +
                    "Left click: card details\n" +
                    "Right click: take a card back";
    }

    void Update()
    {
        if (isDone) return;

        shownTime += Time.deltaTime;
        if (shownTime > 20f)
        {
            isDone = true;
            StartCoroutine(FadeOut());
            return;
        }

        if (Mouse.current == null) return;

        if (Mouse.current.leftButton.wasPressedThisFrame) leftClicked = true;
        if (Mouse.current.rightButton.wasPressedThisFrame) rightClicked = true;

        if (leftClicked && rightClicked)
        {
            isDone = true;
            StartCoroutine(FadeOut());
        }
    }

    System.Collections.IEnumerator FadeOut()
    {
        float duration = 1f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            if (group != null) group.alpha = 1f - (elapsed / duration);
            yield return null;
        }
        gameObject.SetActive(false);
    }
}
