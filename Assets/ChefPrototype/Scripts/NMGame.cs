using UnityEngine;
using UnityEngine.SceneManagement;

public enum GamePhase { Title, Playing, Ended }

// 遊戲流程：開店 → 營業 3 分鐘 → 打烊結算；評價歸零就提早收攤
public class NMGame : MonoBehaviour
{
    public static NMGame Instance { get; private set; }

    public Font font;
    public float dayLength = 180f;
    public int maxReputation = 5;
    public int[] starThresholds = { 600, 1100, 1600 };

    public GamePhase Phase { get; private set; } = GamePhase.Title;
    public float TimeLeft { get; private set; }
    public int Money { get; private set; }
    public int Served { get; private set; }
    public int Angry { get; private set; }
    public int Reputation { get; private set; }
    public bool ClosedEarly { get; private set; }
    public int StartFrame { get; private set; } = -1;

    public bool IsPlaying => Phase == GamePhase.Playing;
    public float Progress => 1f - TimeLeft / dayLength;

    public int Stars
    {
        get
        {
            int s = 0;
            foreach (var t in starThresholds) if (Money >= t) s++;
            return s;
        }
    }

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        TimeLeft = dayLength;
        Reputation = maxReputation;
        QualitySettings.pixelLightCount = 12;
    }

    void Update()
    {
        switch (Phase)
        {
            case GamePhase.Title:
                if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space)) StartDay();
                break;

            case GamePhase.Playing:
                TimeLeft = Mathf.Max(0f, TimeLeft - Time.deltaTime);
                // 時間到後，等最後的客人離開（最多再 15 秒）才打烊
                if (TimeLeft <= 0f)
                {
                    overtime += Time.deltaTime;
                    if (FindObjectsOfType<Customer>().Length == 0 || overtime > 15f) End(false);
                }
                break;

            case GamePhase.Ended:
                if (Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.Space))
                    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                break;
        }
    }

    float overtime;

    public void StartDay()
    {
        if (Phase != GamePhase.Title) return;
        Phase = GamePhase.Playing;
        StartFrame = Time.frameCount;
        TimeLeft = dayLength;
    }

    public void CustomerServed(int amount)
    {
        Money += amount;
        Served++;
    }

    public void CustomerAngry()
    {
        Angry++;
        Reputation = Mathf.Max(0, Reputation - 1);
        if (Reputation <= 0) End(true);
    }

    void End(bool closedEarly)
    {
        if (Phase == GamePhase.Ended) return;
        ClosedEarly = closedEarly;
        Phase = GamePhase.Ended;
        Time.timeScale = 0f;
    }
}
