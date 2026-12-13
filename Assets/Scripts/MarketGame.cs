using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum MarketPhase { Setup, Walking, Shopping, MiniGame, Menu, Ended }

public class Purchase
{
    public string stall;
    public string item;
    public int price;
    public StallKind kind;
    public bool isPrize;
}

// 遊戲主流程：設定預算 → 逛夜市（買東西扣錢）→ 錢花光或走到出口 → 結算
public class MarketGame : MonoBehaviour
{
    public static MarketGame Instance { get; private set; }

    public Font font;
    public PlayerWalker player;
    public float digestPerSecond = 0.25f;

    public MarketPhase Phase { get; private set; } = MarketPhase.Setup;
    public int StartMoney { get; private set; } = 500;
    public int Money { get; private set; }
    public float Fullness { get; private set; }
    public readonly List<Purchase> Purchases = new List<Purchase>();
    public Stall CurrentStall { get; private set; }
    public MiniGame CurrentGame { get; private set; }
    public string EndReason { get; private set; } = "";

    // 正在等老闆製作的食物
    public ShopItem Preparing { get; private set; }
    public float PrepProgress { get; private set; }
    public bool IsPreparing => Preparing != null;

    // 買完後顯示的簡介卡（它長怎樣、怎麼做）
    public ShopItem InfoItem { get; private set; }
    public ItemIntro Intro { get; private set; }

    void ShowIntro(ShopItem item)
    {
        var intro = ItemIntro.Get(item.name);
        if (intro == null) return;
        InfoItem = item;
        Intro = intro;
    }

    public void CloseIntro()
    {
        InfoItem = null;
        Intro = null;
    }

    MarketUI ui;
    Camera cam;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        QualitySettings.pixelLightCount = 8;
        cam = player.GetComponentInChildren<Camera>();
    }

    void Start()
    {
        ui = FindObjectOfType<MarketUI>();
        SetCursor(false);
    }

    void Update()
    {
        if (Phase == MarketPhase.Walking)
        {
            Fullness = Mathf.Max(0f, Fullness - digestPerSecond * Time.deltaTime);
            if (Input.GetKeyDown(KeyCode.Escape)) SetPhase(MarketPhase.Menu);
        }
        else if (Phase == MarketPhase.Menu && Input.GetKeyDown(KeyCode.Escape))
        {
            SetPhase(MarketPhase.Walking);
        }
        else if (Phase == MarketPhase.Shopping && !IsPreparing && Input.GetKeyDown(KeyCode.Escape))
        {
            if (InfoItem != null) CloseIntro();
            else CloseStall();
        }
        else if (Phase == MarketPhase.Ended && Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    // ---------- 流程 ----------

    public void SetBudget(int amount)
    {
        StartMoney = Mathf.Clamp(amount, 100, 5000);
    }

    public void BeginWalking()
    {
        Money = StartMoney;
        SetPhase(MarketPhase.Walking);
        AudioManager.Play("ding");
        ui.Toast($"帶著 NT${StartMoney} 出發逛夜市！", MarketUI.Gold);
    }

    void SetPhase(MarketPhase p)
    {
        Phase = p;
        SetCursor(p == MarketPhase.Walking);
        player.enabled = p == MarketPhase.Walking;
    }

    static void SetCursor(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }

    public void ResumeWalking() => SetPhase(MarketPhase.Walking);

    public void GoHome(string reason)
    {
        if (Phase == MarketPhase.Ended) return;
        EndReason = reason;
        SetPhase(MarketPhase.Ended);
        AudioManager.StopLoop();
        AudioManager.DuckMusic(true);
        AudioManager.Play("end");
    }

    // ---------- 攤位 ----------

    public void OpenStall(Stall stall)
    {
        CurrentStall = stall;
        SetPhase(MarketPhase.Shopping);
    }

    public void CloseStall()
    {
        if (IsPreparing)
        {
            ui.Toast("等一下，老闆還在做！", MarketUI.Warning);
            return;
        }
        CloseIntro();
        CurrentStall = null;
        SetPhase(MarketPhase.Walking);
        CheckBroke();
    }

    public string CannotBuyReason(ShopItem item)
    {
        if (IsPreparing) return "製作中";
        if (Money < item.price) return "錢不夠";
        if (item.IsFood && Fullness + item.fullness > 100f) return "太飽了";
        return null;
    }

    public bool TryBuy(ShopItem item)
    {
        string reason = CannotBuyReason(item);
        if (reason != null)
        {
            ui.Toast(reason == "錢不夠" ? $"錢不夠！還差 NT${item.price - Money}" : "吃不下了…先走一走消化一下", MarketUI.Warning);
            return false;
        }
        Money -= item.price;
        var purchase = new Purchase { stall = CurrentStall.Info.name, item = item.name, price = item.price, kind = CurrentStall.Info.kind };
        Purchases.Add(purchase);
        AudioManager.Play("coins");
        if (item.prepTime > 0f)
        {
            StartCoroutine(Prepare(item, purchase));
        }
        else if (item.IsFood)
        {
            Eat(item);
            ShowIntro(item);
        }
        else
        {
            ui.Toast($"買了 {item.name}，放進包包  -NT${item.price}", MarketUI.Good);
            ShowIntro(item);
        }
        return true;
    }

    // 付錢後等老闆現做，做好才吃得到
    IEnumerator Prepare(ShopItem item, Purchase purchase)
    {
        Preparing = item;
        PrepProgress = 0f;
        ui.Toast(item.IsLottery ? $"付了 NT${item.price}，刮刮看會不會中獎！" : $"付了 NT${item.price}，老闆開始做 {item.name}！", MarketUI.Gold);
        AudioManager.StartLoop(item.PrepSound, item.PrepSound == "chop" ? 0.8f : item.PrepSound == "scratch" ? 0.35f : 0.6f);
        for (float t = 0f; t < item.prepTime; t += Time.deltaTime)
        {
            PrepProgress = t / item.prepTime;
            yield return null;
        }
        PrepProgress = 1f;
        AudioManager.StopLoop();

        // 老闆做好時點點頭
        var vendor = CurrentStall ? CurrentStall.GetComponentInChildren<Animator>() : null;
        if (vendor) vendor.SetTrigger("Happy");

        Preparing = null;
        if (item.IsLottery) RevealLottery(item, purchase);
        else if (item.IsFortune) RevealFortune(purchase);
        else if (item.IsGacha) RevealGacha(purchase);
        else
        {
            AudioManager.Play("ding");
            if (item.IsFood) Eat(item);
            else ui.Toast($"{item.name} 做好了！", MarketUI.Good);
            ShowIntro(item);
        }
    }

    void RevealGacha(Purchase purchase)
    {
        string toy = MarketData.DrawGacha();
        purchase.item = $"扭蛋（{toy}）";
        AudioManager.Play("win");
        ui.Toast($"轉到了：{toy}！", MarketUI.Gold);
    }

    // ---------- 公共設施 ----------

    float lastPhotoTime = -10f;

    public void UseFacility(Stall stall)
    {
        switch (stall.Info.facility)
        {
            case FacilityType.Dining:
            case FacilityType.Bench:
                float before = Fullness;
                Fullness = Mathf.Max(0f, Fullness - 35f);
                AudioManager.Play("ding");
                ui.Toast(before > 0f ? $"坐下來休息一下…飽足度 -{Mathf.RoundToInt(before - Fullness)}，又吃得下了！" : "休息一下，準備繼續逛！", MarketUI.Good);
                break;
            case FacilityType.Temple:
                AudioManager.Play("shake");
                ui.Toast(MarketData.DrawBlessing(), MarketUI.Gold);
                break;
            case FacilityType.PhotoWall:
                if (Time.time - lastPhotoTime < 2f) return;
                lastPhotoTime = Time.time;
                StartCoroutine(TakePhoto());
                break;
            default:
                ui.Toast("這裡是公廁 Restroom", MarketUI.Good);
                break;
        }
    }

    // 拍照：截圖存到「圖片」資料夾（找不到就存到遊戲資料夾）
    IEnumerator TakePhoto()
    {
        AudioManager.Play("click");
        yield return new WaitForEndOfFrame();
        string folder = System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyPictures);
        if (string.IsNullOrEmpty(folder) || !System.IO.Directory.Exists(folder)) folder = Application.persistentDataPath;
        string path = System.IO.Path.Combine(folder, $"星光夜市_{System.DateTime.Now:yyyyMMdd_HHmmss}.png");
        ScreenCapture.CaptureScreenshot(path);
        ui.Toast("喀嚓！照片已存到：" + folder, MarketUI.Gold);
    }

    void RevealFortune(Purchase purchase)
    {
        string fortune = MarketData.DrawFortune();
        string level = fortune.Split('｜')[0];
        purchase.item = $"算命（{level}）";
        AudioManager.Play(level.Contains("大吉") ? "jackpot" : "ding");
        ui.Toast(fortune, MarketUI.Gold);
    }

    void RevealLottery(ShopItem item, Purchase purchase)
    {
        int win = MarketData.DrawLottery(item.price);
        Money += win;
        purchase.item = win > 0 ? $"刮刮樂（中了 ${win}）" : "刮刮樂（沒中）";
        if (win > item.price)
        {
            AudioManager.Play("jackpot");
            ui.Toast($"中獎了！！獲得 NT${win}", MarketUI.Gold);
        }
        else if (win > 0)
        {
            AudioManager.Play("coins");
            ui.Toast($"中了 NT${win}，剛好回本！", MarketUI.Good);
        }
        else
        {
            AudioManager.Play("lose");
            ui.Toast("銘謝惠顧…下次再來！", MarketUI.Warning);
        }
    }

    void Eat(ShopItem item)
    {
        Fullness = Mathf.Min(100f, Fullness + item.fullness);
        ui.Toast($"{item.name} 做好了，好吃！  飽足度 +{item.fullness}", MarketUI.Good);
    }

    // 錢少到什麼都買不起時，結束這一晚
    void CheckBroke()
    {
        if (Phase == MarketPhase.Walking && Money < MarketData.CheapestPrice)
            StartCoroutine(BrokeSoon());
    }

    IEnumerator BrokeSoon()
    {
        ui.Toast(Money == 0 ? "錢包空空了！" : "剩下的錢什麼都買不起了…", MarketUI.Warning);
        yield return new WaitForSeconds(2f);
        GoHome(Money == 0 ? "錢花光了！" : "錢快花光了，該回家了");
    }

    // ---------- 小遊戲 ----------

    public void StartMiniGame(MiniGame game)
    {
        if (Money < MarketData.GamePrice)
        {
            ui.Toast("錢不夠玩了！", MarketUI.Warning);
            return;
        }
        Money -= MarketData.GamePrice;
        AudioManager.Play("coins");
        Purchases.Add(new Purchase { stall = CurrentStall.Info.name, item = "玩一次" + game.gameName, price = MarketData.GamePrice, kind = StallKind.Game });
        CurrentGame = game;
        Phase = MarketPhase.MiniGame;
        SetCursor(false);
        StartCoroutine(MoveCamera(game.viewPoint.position, game.viewPoint.rotation, () => game.Begin()));
    }

    public void EndMiniGame(MiniGame game, string prize, string result)
    {
        AudioManager.StopLoop();
        AudioManager.Play(prize.Contains("安慰獎") ? "lose" : "win");
        if (!string.IsNullOrEmpty(prize))
            Purchases.Add(new Purchase { stall = CurrentStall.Info.name, item = prize, price = 0, kind = StallKind.Game, isPrize = true });
        ui.ShowGameResult(result, prize);
    }

    public void LeaveMiniGame()
    {
        CurrentGame = null;
        StartCoroutine(MoveCamera(player.HeadPosition, player.HeadRotation, () =>
        {
            player.ResetCamera();
            CloseStall();
        }));
    }

    IEnumerator MoveCamera(Vector3 pos, Quaternion rot, System.Action done)
    {
        Vector3 p0 = cam.transform.position;
        Quaternion r0 = cam.transform.rotation;
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.5f)
        {
            float k = Mathf.SmoothStep(0f, 1f, t);
            cam.transform.SetPositionAndRotation(Vector3.Lerp(p0, pos, k), Quaternion.Slerp(r0, rot, k));
            yield return null;
        }
        cam.transform.SetPositionAndRotation(pos, rot);
        done?.Invoke();
    }

    // ---------- 結算 ----------

    public int Spent => StartMoney - Money;

    public List<string> Titles()
    {
        int foods = 0, goods = 0, prizes = 0, games = 0;
        foreach (var p in Purchases)
        {
            if (p.isPrize) prizes++;
            else if (p.kind == StallKind.Game) games++;
            else if (p.kind == StallKind.Goods) goods++;
            else foods++;
        }
        var titles = new List<string>();
        if (foods >= 6) titles.Add("夜市美食家");
        else if (foods >= 3) titles.Add("小吃愛好者");
        if (games >= 2) titles.Add("遊戲高手");
        if (goods >= 2) titles.Add("購物達人");
        if (Money >= StartMoney / 2 && Purchases.Count > 0) titles.Add("精打細算");
        if (Money == 0) titles.Add("花好花滿");
        if (titles.Count == 0) titles.Add("夜市新手");
        return titles;
    }
}
