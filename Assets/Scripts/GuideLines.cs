// 入口導覽員的台詞（給老師的 DialogueManager 用）
public static class GuideLines
{
    public static DialogueLine[] All => new[]
    {
        L("歡迎來到饒河街觀光夜市！"),
        L("中間一排攤位背對背，左邊美食街、右邊老街。"),
        L("胡椒餅和雞排很熱門，要排隊喔。"),
        L("按 Tab 切到手，射線指攤位按左鍵。"),
        L("錢花完或走到出口，就能回家結算！"),
    };

    static DialogueLine L(string text) => new DialogueLine { speaker = "導覽員", text = text };
}
