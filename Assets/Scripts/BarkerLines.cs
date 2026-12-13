using System.Collections.Generic;

// 老闆叫賣的台詞（字幕泡泡）：代表性攤位用專屬台詞，其他依攤位類型套通用句
public static class BarkerLines
{
    static readonly Dictionary<string, string[]> Special = new Dictionary<string, string[]>
    {
        { "豪大雞排", new[] { "雞排剛起鍋，趁熱吃喔！", "比臉還大的雞排！", "要切要辣嗎？" } },
        { "胡椒餅", new[] { "胡椒餅剛出爐，小心燙！", "炭烤胡椒餅，皮脆肉多汁！" } },
        { "珍珠奶茶", new[] { "珍奶半糖少冰最對味！", "黑糖珍珠現煮的喔！" } },
        { "蚵仔煎", new[] { "蚵仔煎現煎，蚵仔超大顆！", "加個蛋更香喔！" } },
        { "臭豆腐", new[] { "臭豆腐，聞臭吃香！", "泡菜加量不加價！" } },
        { "鹽酥雞", new[] { "鹽酥雞，要不要加九層塔？", "挑好放籃子裡喔！" } },
        { "射氣球", new[] { "射破三顆就有獎！", "來喔，試試手氣！" } },
        { "撈金魚", new[] { "撈金魚，紙網別弄破！", "撈到可以帶回家喔！" } },
        { "套圈圈", new[] { "套中就是你的！", "三個圈圈五十塊！" } },
        { "夾娃娃機", new[] { "保夾喔，再試一次！", "今天剛補貨！" } },
        { "大腸包小腸", new[] { "大腸包小腸，台灣熱狗堡！" } },
        { "糖葫蘆", new[] { "糖葫蘆，酸酸甜甜！" } },
        { "刮刮樂", new[] { "刮刮看，說不定中大獎！" } },
    };

    public static string[] For(StallInfo info)
    {
        if (info.kind == StallKind.Facility) return new string[0];
        if (Special.TryGetValue(info.name, out var lines)) return lines;
        string first = info.items != null && info.items.Length > 0 ? info.items[0].name : info.name;
        switch (info.kind)
        {
            case StallKind.Food: return new[] { $"{first}好吃喔！", "現做的，來嚐嚐！", $"{info.name}，快來喔！" };
            case StallKind.Game: return new[] { "來玩喔，有大獎！", $"{info.name}，試試看！" };
            default: return new[] { $"{info.name}，進來看看！", "隨便看隨便挑！" };
        }
    }
}
