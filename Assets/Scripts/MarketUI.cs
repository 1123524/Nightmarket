using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// 所有畫面 UI：設定預算、錢包與飽足度、攤位商店、小遊戲、包包、結算
public class MarketUI : MonoBehaviour
{
    public static MarketUI Instance { get; private set; }

    public static readonly Color Gold = new Color(1f, 0.82f, 0.3f);
    public static readonly Color Good = new Color(0.5f, 1f, 0.55f);
    public static readonly Color Warning = new Color(1f, 0.5f, 0.42f);
    static readonly Color PanelColor = new Color(0.08f, 0.04f, 0.1f, 0.92f);
    static readonly Color ButtonColor = new Color(0.85f, 0.25f, 0.2f);
    static readonly Color ButtonDisabled = new Color(0.35f, 0.33f, 0.35f);

    MarketGame game;
    Font font;
    Transform root;

    GameObject setupPanel, hud, shopPanel, menuPanel, bagPanel, endPanel, resultPanel, gameHud, introPanel;
    Text introTitle, introBody, introCredit;
    RawImage introImage;
    AspectRatioFitter introFitter;
    RenderTexture previewRT;
    Camera previewCam;
    ShopItem shownIntro;
    float orbit;
    Text budgetText, walletText, fullText, bagText, promptText, toastText, shopTitle, shopWallet, bagList, endText, resultText, gameStatus;
    RectTransform fullFill;
    Image fullFillImage;
    Transform shopRows;
    GameObject prepBox;
    Text prepText;
    RectTransform prepFill;
    bool shownPreparing;
    float toastTimer;
    Stall shownStall;
    int shownMoney = -1;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        game = MarketGame.Instance;
        font = game.font;

        if (FindObjectOfType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        var canvasGo = new GameObject("UI Canvas");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        canvasGo.AddComponent<GraphicRaycaster>();
        root = canvasGo.transform;

        BuildHud();
        BuildSetup();
        BuildShop();
        BuildMenu();
        BuildBag();
        BuildResult();
        BuildIntro();
        BuildEnd();
    }

    // ---------- 建立畫面 ----------

    void BuildHud()
    {
        hud = Group("HUD");
        var walletBg = Panel(hud.transform, new Color(0.08f, 0.04f, 0.1f, 0.75f));
        Place(walletBg.rectTransform, new Vector2(0f, 1f), new Vector2(250, -70), new Vector2(460, 120));
        walletText = Label(walletBg.transform, 42, TextAnchor.UpperLeft, Gold);
        Place(walletText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -36), new Vector2(420, 56));
        fullText = Label(walletBg.transform, 26, TextAnchor.MiddleLeft, Color.white);
        Place(fullText.rectTransform, new Vector2(0f, 0f), new Vector2(80, 28), new Vector2(140, 36));
        fullText.text = "飽足度";
        var barBg = Panel(walletBg.transform, new Color(0.2f, 0.2f, 0.2f));
        Place(barBg.rectTransform, new Vector2(0f, 0f), new Vector2(285, 28), new Vector2(260, 20));
        fullFillImage = Panel(barBg.transform, new Color(1f, 0.6f, 0.2f));
        fullFill = fullFillImage.rectTransform;
        StretchLeft(fullFill);

        var bagBg = Panel(hud.transform, new Color(0.08f, 0.04f, 0.1f, 0.75f));
        Place(bagBg.rectTransform, new Vector2(1f, 1f), new Vector2(-200, -50), new Vector2(360, 80));
        bagText = Label(bagBg.transform, 32, TextAnchor.MiddleCenter, Color.white);
        Stretch(bagText.rectTransform, 0);

        var cross = Panel(hud.transform, new Color(1f, 1f, 1f, 0.85f));
        Place(cross.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(8, 8));

        promptText = Label(hud.transform, 38, TextAnchor.MiddleCenter, Color.white);
        Place(promptText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -90), new Vector2(1200, 60));

        var help = Label(hud.transform, 24, TextAnchor.LowerLeft, new Color(1f, 1f, 1f, 0.75f));
        Place(help.rectTransform, new Vector2(0f, 0f), new Vector2(420, 40), new Vector2(800, 40));
        help.text = "WASD 走路　Shift 快走　滑鼠 看　E 逛攤位　Tab 包包　Esc 選單";

        toastText = Label(root, 44, TextAnchor.MiddleCenter, Gold);
        Place(toastText.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 270), new Vector2(1600, 70));

        gameHud = Group("GameHud");
        var gBg = Panel(gameHud.transform, new Color(0.08f, 0.04f, 0.1f, 0.8f));
        Place(gBg.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 70), new Vector2(1200, 80));
        gameStatus = Label(gBg.transform, 36, TextAnchor.MiddleCenter, Color.white);
        Stretch(gameStatus.rectTransform, 0);
    }

    void BuildSetup()
    {
        setupPanel = Panel(root, new Color(0.05f, 0.02f, 0.08f, 0.88f)).gameObject;
        Stretch(setupPanel.GetComponent<RectTransform>(), 0);
        var t = setupPanel.transform;

        var title = Label(t, 120, TextAnchor.MiddleCenter, Gold);
        Place(title.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 360), new Vector2(1600, 150));
        title.text = "星光夜市";
        var sub = Label(t, 44, TextAnchor.MiddleCenter, new Color(1f, 0.6f, 0.5f));
        Place(sub.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 265), new Vector2(1600, 60));
        sub.text = "Taiwan Night Market Walk";

        var q = Label(t, 44, TextAnchor.MiddleCenter, Color.white);
        Place(q.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 160), new Vector2(1600, 60));
        q.text = "今晚要帶多少錢去逛夜市？";

        Button(t, "－100", new Vector2(-330, 50), new Vector2(160, 90), () => ChangeBudget(-100));
        budgetText = Label(t, 90, TextAnchor.MiddleCenter, Gold);
        Place(budgetText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 50), new Vector2(460, 110));
        Button(t, "＋100", new Vector2(330, 50), new Vector2(160, 90), () => ChangeBudget(100));

        int[] presets = { 300, 500, 1000, 2000 };
        for (int i = 0; i < presets.Length; i++)
        {
            int v = presets[i];
            Button(t, $"NT${v}", new Vector2(-330 + i * 220, -70), new Vector2(190, 70), () => { game.SetBudget(v); RefreshBudget(); }, new Color(0.3f, 0.3f, 0.45f));
        }

        Button(t, "出發逛夜市！", new Vector2(0, -200), new Vector2(460, 100), () => game.BeginWalking(), new Color(0.2f, 0.65f, 0.3f));

        var help = Label(t, 30, TextAnchor.MiddleCenter, new Color(1f, 1f, 1f, 0.8f));
        Place(help.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -360), new Vector2(1700, 120));
        help.text = "街道兩旁有吃的、玩的、買的攤位，每買一樣就會從錢包扣錢\n錢花光或走到街尾出口就結束，看看今晚收穫多少！";
        RefreshBudget();
    }

    void BuildShop()
    {
        shopPanel = Panel(root, PanelColor).gameObject;
        var rt = shopPanel.GetComponent<RectTransform>();
        Place(rt, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1000, 760));
        var t = shopPanel.transform;

        shopTitle = Label(t, 64, TextAnchor.MiddleCenter, Gold);
        Place(shopTitle.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -78), new Vector2(940, 130));

        var rows = new GameObject("Rows", typeof(RectTransform));
        rows.transform.SetParent(t, false);
        shopRows = rows.transform;
        Place((RectTransform)shopRows, new Vector2(0.5f, 1f), new Vector2(0, -165), new Vector2(920, 10));

        // 製作中的進度條（蓋在商品列表上）
        // 製作中只在畫面下方顯示一條小進度條，不擋住攤位
        prepBox = Panel(root, new Color(0.08f, 0.04f, 0.1f, 0.8f)).gameObject;
        Place(prepBox.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0, 150), new Vector2(900, 140));
        prepText = Label(prepBox.transform, 34, TextAnchor.MiddleCenter, Color.white);
        Place(prepText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 28), new Vector2(860, 80));
        var prepBg = Panel(prepBox.transform, new Color(0.25f, 0.25f, 0.25f));
        Place(prepBg.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -42), new Vector2(700, 26));
        prepFill = Panel(prepBg.transform, new Color(1f, 0.65f, 0.2f)).rectTransform;
        StretchLeft(prepFill);
        prepBox.SetActive(false);

        shopWallet = Label(t, 34, TextAnchor.MiddleLeft, Gold);
        Place(shopWallet.rectTransform, new Vector2(0f, 0f), new Vector2(260, 60), new Vector2(440, 60));
        Button(t, "離開（Esc）", new Vector2(300, -320), new Vector2(260, 80), () => game.CloseStall(), new Color(0.3f, 0.3f, 0.45f));
    }

    void BuildMenu()
    {
        menuPanel = Panel(root, PanelColor).gameObject;
        Place(menuPanel.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(700, 420));
        var title = Label(menuPanel.transform, 56, TextAnchor.MiddleCenter, Gold);
        Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -70), new Vector2(600, 80));
        title.text = "休息一下";
        Button(menuPanel.transform, "繼續逛", new Vector2(0, 10), new Vector2(380, 90), () => game.ResumeWalking(), new Color(0.2f, 0.65f, 0.3f));
        Button(menuPanel.transform, "回家結算", new Vector2(0, -120), new Vector2(380, 90), () => game.GoHome("提早回家囉"));
    }

    void BuildBag()
    {
        bagPanel = Panel(root, PanelColor).gameObject;
        Place(bagPanel.GetComponent<RectTransform>(), new Vector2(1f, 0.5f), new Vector2(-330, 0), new Vector2(600, 820));
        var title = Label(bagPanel.transform, 48, TextAnchor.MiddleCenter, Gold);
        Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -50), new Vector2(560, 70));
        title.text = "我的包包";
        bagList = Label(bagPanel.transform, 30, TextAnchor.UpperLeft, Color.white);
        Place(bagList.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -440), new Vector2(520, 700));
        bagList.verticalOverflow = VerticalWrapMode.Truncate;
    }

    // ---------- 簡介卡：左邊即時 3D 畫面，右邊介紹和做法 ----------

    void BuildIntro()
    {
        introPanel = Panel(root, new Color(0.08f, 0.04f, 0.1f, 0.96f)).gameObject;
        Place(introPanel.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0, 20), new Vector2(1680, 860));
        var t = introPanel.transform;

        // 沒有照片時的備用畫面：另一台相機繞著攤位轉
        previewRT = new RenderTexture(960, 720, 24);
        var camGo = new GameObject("IntroPreviewCamera");
        previewCam = camGo.AddComponent<Camera>();
        previewCam.CopyFrom(Camera.main);
        previewCam.fieldOfView = 42f;
        previewCam.targetTexture = previewRT;
        previewCam.enabled = false;

        // 左邊：成品照片（保持原本的長寬比）
        var frame = Panel(t, new Color(0f, 0f, 0f, 1f));
        Place(frame.rectTransform, new Vector2(0f, 1f), new Vector2(430, -360), new Vector2(800, 600));
        var imgGo = new GameObject("Photo", typeof(RectTransform));
        imgGo.transform.SetParent(frame.transform, false);
        introImage = imgGo.AddComponent<RawImage>();
        introImage.raycastTarget = false;
        introFitter = imgGo.AddComponent<AspectRatioFitter>();
        introFitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        introCredit = Label(t, 18, TextAnchor.UpperLeft, new Color(0.65f, 0.65f, 0.65f));
        Place(introCredit.rectTransform, new Vector2(0f, 1f), new Vector2(430, -680), new Vector2(800, 30));

        // 右邊：名稱和簡介
        introTitle = Label(t, 60, TextAnchor.UpperLeft, Gold);
        Place(introTitle.rectTransform, new Vector2(0f, 1f), new Vector2(1250, -110), new Vector2(780, 150));
        introBody = Label(t, 32, TextAnchor.UpperLeft, Color.white);
        Place(introBody.rectTransform, new Vector2(0f, 1f), new Vector2(1250, -430), new Vector2(780, 460));
        introBody.lineSpacing = 1.15f;

        Button(t, "繼續逛 Continue（Esc）", new Vector2(0, -375), new Vector2(520, 80), () => game.CloseIntro(), new Color(0.2f, 0.65f, 0.3f));
        introPanel.SetActive(false);
    }

    bool usingPhoto;

    void RefreshIntro()
    {
        shownIntro = game.InfoItem;
        var item = game.InfoItem;
        var intro = game.Intro;
        introTitle.text = $"{item.name}\n<size=34><color=#DDDDDD>{item.En}</color></size>";
        introBody.text = $"{intro.zh}\n\n<size=26><color=#BBBBBB>{intro.en}</color></size>";

        var photo = ItemPhoto.Get(item.name);
        var tex = photo != null ? Resources.Load<Texture2D>("Photos/" + photo.file) : null;
        usingPhoto = tex != null;
        if (usingPhoto)
        {
            introImage.texture = tex;
            introFitter.aspectRatio = (float)tex.width / tex.height;
            introCredit.text = $"Photo: {photo.artist} / {photo.license}";
        }
        else
        {
            introImage.texture = previewRT;
            introFitter.aspectRatio = 4f / 3f;
            introCredit.text = "";
        }
        orbit = 0f;
    }

    // 相機慢慢繞著攤位前面的成品和設備轉
    void UpdatePreviewCamera()
    {
        var stall = game.CurrentStall;
        if (stall == null) return;
        orbit += Time.deltaTime * 0.35f;
        float yaw = Mathf.Sin(orbit) * 40f;
        var s = stall.transform;
        bool food = stall.Info.kind == StallKind.Food;
        Vector3 center = s.TransformPoint(food ? new Vector3(-0.3f, 1.15f, 0.8f) : new Vector3(0f, 1.35f, 0.2f));
        Vector3 offset = s.rotation * (Quaternion.Euler(0f, yaw, 0f) * new Vector3(0f, food ? 0.75f : 0.6f, food ? 1.7f : 2.4f));
        previewCam.transform.position = center + offset;
        previewCam.transform.LookAt(center);
    }

    void BuildResult()
    {
        resultPanel = Panel(root, PanelColor).gameObject;
        Place(resultPanel.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0, 60), new Vector2(900, 440));
        resultText = Label(resultPanel.transform, 46, TextAnchor.MiddleCenter, Color.white);
        Place(resultText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -150), new Vector2(840, 240));
        Button(resultPanel.transform, "繼續逛夜市", new Vector2(0, -140), new Vector2(380, 90), () =>
        {
            resultPanel.SetActive(false);
            game.LeaveMiniGame();
        }, new Color(0.2f, 0.65f, 0.3f));
        resultPanel.SetActive(false);
    }

    void BuildEnd()
    {
        endPanel = Panel(root, new Color(0.05f, 0.02f, 0.08f, 0.93f)).gameObject;
        Stretch(endPanel.GetComponent<RectTransform>(), 0);
        endText = Label(endPanel.transform, 36, TextAnchor.UpperCenter, Color.white);
        Place(endText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -460), new Vector2(1600, 840));
        Button(endPanel.transform, "再逛一次（R）", new Vector2(0, -440), new Vector2(420, 90),
            () => UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex),
            new Color(0.2f, 0.65f, 0.3f));
    }

    // ---------- 更新 ----------

    void Update()
    {
        var phase = game.Phase;
        setupPanel.SetActive(phase == MarketPhase.Setup);
        hud.SetActive(phase == MarketPhase.Walking || phase == MarketPhase.Shopping || phase == MarketPhase.Menu);
        gameHud.SetActive(phase == MarketPhase.MiniGame && game.CurrentGame != null && !resultPanel.activeSelf);
        bool showIntro = phase == MarketPhase.Shopping && game.InfoItem != null;
        shopPanel.SetActive(phase == MarketPhase.Shopping && !game.IsPreparing && !showIntro);   // 製作中、看簡介時先收起列表
        introPanel.SetActive(showIntro);
        if (showIntro && game.InfoItem != shownIntro) RefreshIntro();
        previewCam.enabled = showIntro && !usingPhoto;
        if (previewCam.enabled) UpdatePreviewCamera();
        if (!showIntro) shownIntro = null;
        menuPanel.SetActive(phase == MarketPhase.Menu);
        bagPanel.SetActive(phase == MarketPhase.Walking && Input.GetKey(KeyCode.Tab));
        if (phase != MarketPhase.Ended) endPanel.SetActive(false);
        if (game.CurrentGame == null) resultPanel.SetActive(false);

        walletText.text = $"錢包  NT${game.Money}";
        fullFill.anchorMax = new Vector2(game.Fullness / 100f, 1f);
        fullFillImage.color = game.Fullness > 85f ? new Color(1f, 0.35f, 0.3f) : new Color(1f, 0.6f, 0.2f);
        bagText.text = $"戰利品 {game.Purchases.Count(p => p.isPrize || p.kind != StallKind.Game)} 件（Tab）";

        promptText.text = "";
        if (phase == MarketPhase.Walking)
        {
            if (game.player.LookedAtStall) promptText.text = game.player.LookedAtStall.Prompt;
            else if (game.player.AtExit) promptText.text = "【Esc】選單 → 回家結算";
        }

        if (phase == MarketPhase.Shopping && (game.CurrentStall != shownStall || game.Money != shownMoney || game.IsPreparing != shownPreparing)) RefreshShop();
        prepBox.SetActive(phase == MarketPhase.Shopping && game.IsPreparing);
        if (prepBox.activeSelf)
        {
            var item = game.Preparing;
            float left = item.prepTime * (1f - game.PrepProgress);
            string dots = new string('.', 1 + (int)(Time.time * 3f) % 3);
            prepText.text = $"老闆{item.PrepVerb}{dots}　<color=#FFD24A>{item.name}</color>　<size=28>還要 {left:0.0} 秒</size>\n<size=24><color=#CCCCCC>{item.En}</color></size>";
            prepFill.anchorMax = new Vector2(game.PrepProgress, 1f);
        }
        if (phase != MarketPhase.Shopping) shownStall = null;
        if (gameHud.activeSelf) gameStatus.text = game.CurrentGame.Status;
        if (bagPanel.activeSelf) bagList.text = BagSummary();

        if (phase == MarketPhase.Ended && !endPanel.activeSelf)
        {
            endPanel.SetActive(true);
            endText.text = EndSummary();
        }

        if (toastTimer > 0f)
        {
            toastTimer -= Time.deltaTime;
            var c = toastText.color;
            c.a = Mathf.Clamp01(toastTimer / 0.4f);
            toastText.color = c;
        }
    }

    public void Toast(string message, Color color)
    {
        toastText.text = message;
        toastText.color = color;
        if (color == Warning) AudioManager.Play("error", 0.5f);
        toastTimer = 2.2f;
    }

    public void ShowGameResult(string result, string prize)
    {
        resultPanel.SetActive(true);
        resultText.text = $"{result}\n\n<color=#FFD24A>獲得：{prize}</color>";
    }

    void ChangeBudget(int delta)
    {
        game.SetBudget(game.StartMoney + delta);
        RefreshBudget();
    }

    void RefreshBudget()
    {
        budgetText.text = $"NT${game.StartMoney}";
    }

    void RefreshShop()
    {
        shownStall = game.CurrentStall;
        shownMoney = game.Money;
        shownPreparing = game.IsPreparing;
        foreach (Transform c in shopRows) Destroy(c.gameObject);

        var info = shownStall.Info;
        string kind = info.kind == StallKind.Food ? "小吃" : info.kind == StallKind.Goods ? "商品" : "遊戲";
        string method = MarketData.CookingMethod(info.name);
        shopTitle.text = $"{info.name}　<size=36><color=#BBBBBB>{kind}</color></size>\n<size=30><color=#DDDDDD>{info.En}</color>{(method != "" ? $"　<color=#FFB060>{method}</color>" : "")}</size>";
        shopWallet.text = $"錢包  NT${game.Money}";

        if (info.kind == StallKind.Game)
        {
            var mg = shownStall.miniGame;
            var desc = Label(shopRows, 34, TextAnchor.UpperCenter, Color.white);
            Place(desc.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -100), new Vector2(880, 200));
            desc.text = mg.description;
            bool ok = game.Money >= MarketData.GamePrice;
            Button(shopRows, ok ? $"玩一次  NT${MarketData.GamePrice}" : "錢不夠了", new Vector2(0, -300), new Vector2(420, 100),
                () => { if (ok) game.StartMiniGame(mg); }, ok ? ButtonColor : ButtonDisabled);
            return;
        }

        for (int i = 0; i < info.items.Length; i++)
        {
            var item = info.items[i];
            float y = -70 - i * 150;
            var row = Panel(shopRows, new Color(1f, 1f, 1f, 0.06f));
            Place(row.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, y), new Vector2(900, 140));
            var name = Label(row.transform, 40, TextAnchor.UpperLeft, Color.white);
            Place(name.rectTransform, new Vector2(0f, 1f), new Vector2(330, -42), new Vector2(620, 56));
            name.text = item.name + (item.En != "" ? $"  <size=26><color=#CCCCCC>{item.En}</color></size>" : "");
            var d = Label(row.transform, 26, TextAnchor.UpperLeft, new Color(0.8f, 0.8f, 0.8f));
            Place(d.rectTransform, new Vector2(0f, 1f), new Vector2(330, -98), new Vector2(620, 60));
            // 第二行：飽足度、製作時間；第三行：說明
            string tags = (item.IsFood ? $"<color=#FFB060>飽足 +{item.fullness}</color>　" : "")
                + (item.prepTime > 0f ? $"<color=#9AD0FF>現做 {item.prepTime:0.#} 秒</color>" : "");
            d.text = (tags != "" ? tags + "\n" : "") + item.desc;

            string reason = game.CannotBuyReason(item);
            var captured = item;
            var b = Button(row.transform, reason ?? $"買  NT${item.price}", Vector2.zero, new Vector2(230, 80),
                () => game.TryBuy(captured), reason == null ? ButtonColor : ButtonDisabled);
            Place((RectTransform)b.transform, new Vector2(1f, 0.5f), new Vector2(-135, 0), new Vector2(230, 80));
        }
    }

    string BagSummary()
    {
        if (game.Purchases.Count == 0) return "<color=#AAAAAA>還沒買任何東西</color>";
        var lines = new List<string>();
        foreach (var g in game.Purchases.Where(p => !(p.kind == StallKind.Game && !p.isPrize)).GroupBy(p => p.item))
        {
            var p = g.First();
            lines.Add($"{(p.isPrize ? "★" : p.kind == StallKind.Food ? "●" : "■")} {g.Key}{(g.Count() > 1 ? $" ×{g.Count()}" : "")}");
        }
        int plays = game.Purchases.Count(p => p.kind == StallKind.Game && !p.isPrize);
        if (plays > 0) lines.Add($"<color=#AAAAAA>玩了 {plays} 次遊戲</color>");
        return string.Join("\n", lines);
    }

    string EndSummary()
    {
        var foods = game.Purchases.Where(p => p.kind == StallKind.Food).Select(p => p.item).ToList();
        var goods = game.Purchases.Where(p => p.kind == StallKind.Goods).Select(p => p.item).ToList();
        var prizes = game.Purchases.Where(p => p.isPrize).Select(p => p.item).ToList();
        int plays = game.Purchases.Count(p => p.kind == StallKind.Game && !p.isPrize);

        string Join(List<string> l) => l.Count == 0 ? "<color=#888888>（沒有）</color>" : string.Join("、", l);

        return
            $"<size=80><color=#FFD24A>{game.EndReason}</color></size>\n\n" +
            $"帶了 NT${game.StartMoney}　花了 <color=#FF8A70>NT${game.Spent}</color>　剩下 <color=#80FF99>NT${game.Money}</color>\n\n" +
            $"<color=#FFB060>吃了（{foods.Count}）</color>：{Join(foods)}\n" +
            $"<color=#C8A0FF>買了（{goods.Count}）</color>：{Join(goods)}\n" +
            $"<color=#80D0FF>玩了 {plays} 次遊戲，贏得</color>：{Join(prizes)}\n\n" +
            $"今晚的稱號：<size=56><color=#FFD24A>{string.Join("・", game.Titles())}</color></size>";
    }

    // ---------- UI 工具 ----------

    GameObject Group(string name)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(root, false);
        Stretch((RectTransform)go.transform, 0);
        return go;
    }

    Image Panel(Transform parent, Color color)
    {
        var go = new GameObject("Panel", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        img.color = color;
        return img;
    }

    Text Label(Transform parent, int size, TextAnchor anchor, Color color)
    {
        var go = new GameObject("Text", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var t = go.AddComponent<Text>();
        t.font = font;
        t.fontSize = size;
        t.alignment = anchor;
        t.color = color;
        t.supportRichText = true;
        t.raycastTarget = false;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        var o = go.AddComponent<Outline>();
        o.effectColor = new Color(0f, 0f, 0f, 0.8f);
        o.effectDistance = new Vector2(2, -2);
        return t;
    }

    Button Button(Transform parent, string label, Vector2 pos, Vector2 size, UnityEngine.Events.UnityAction onClick, Color? color = null)
    {
        var img = Panel(parent, color ?? ButtonColor);
        Place(img.rectTransform, new Vector2(0.5f, 0.5f), pos, size);
        var b = img.gameObject.AddComponent<Button>();
        b.targetGraphic = img;
        b.onClick.AddListener(() => AudioManager.Play("click"));
        b.onClick.AddListener(onClick);
        var colors = b.colors;
        colors.highlightedColor = new Color(1.2f, 1.2f, 1.2f);
        colors.pressedColor = new Color(0.8f, 0.8f, 0.8f);
        b.colors = colors;
        var t = Label(img.transform, Mathf.RoundToInt(Mathf.Min(40, size.y * 0.45f)), TextAnchor.MiddleCenter, Color.white);
        Stretch(t.rectTransform, 4);
        t.text = label;
        return b;
    }

    static void Place(RectTransform rt, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = rt.anchorMax = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    static void Stretch(RectTransform rt, float pad)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(pad, pad);
        rt.offsetMax = new Vector2(-pad, -pad);
    }

    static void StretchLeft(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }
}
