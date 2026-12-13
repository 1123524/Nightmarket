using UnityEngine;

// 第二條街「老街」：在地小吃、傳統手藝、新遊戲，和用餐區、廟口等公共設施
// 美食街走到底 → 盡頭廣場 → 轉進老街往回走
public static partial class MarketData
{
    static Color Brown => new Color(0.55f, 0.3f, 0.15f);
    static Color Gray => new Color(0.45f, 0.45f, 0.5f);

    static StallInfo Facility(string name, FacilityType type, Color c) =>
        new StallInfo { name = name, kind = StallKind.Facility, facility = type, color = c, props = new string[0], items = new ShopItem[0] };

    static StallInfo Craft(string name, Color c, params ShopItem[] items) =>
        new StallInfo { name = name, kind = StallKind.Goods, color = c, props = new string[0], items = items };

    // 中間那排，面向老街
    public static readonly StallInfo[] BLeft =
    {
        Goods("古早味柑仔店", Green,
            new ShopItem("彈珠汽水", 35, 5, "瓶口卡著一顆彈珠的汽水"),
            new ShopItem("古早味糖果", 50, 5, "一包玻璃罐裡的古早味糖果"),
            new ShopItem("麥芽餅", 30, 10, "蘇打餅夾麥芽糖")),
        Food("肉圓", Red, new string[0],
            new ShopItem("肉圓", 50, 30, "Q 彈外皮包豬肉和筍丁，淋上甜辣醬")),
        Game("棒球九宮格", Blue, GameType.Pitching),
        Food("筒仔米糕", Brown, new string[0],
            new ShopItem("筒仔米糕", 45, 30, "竹筒蒸的油飯，倒扣上桌")),
        Craft("捏麵人", Pink,
            new ShopItem("捏麵人", 150, 0, "老師傅現場捏一隻可愛的生肖")),
        Facility("用餐區", FacilityType.Dining, Orange),
        Food("蔥肉捲", Orange, new string[0],
            new ShopItem("蔥肉捲", 50, 20, "豬肉片包青蔥，炭火烤到焦香")),
        Food("豬血糕", Purple, new string[0],
            new ShopItem("豬血糕", 35, 20, "沾醬後裹上花生粉和香菜")),
        Goods("襪子專賣", Teal,
            new ShopItem("珍奶襪", 99, 0, "腳上也有珍珠奶茶"),
            new ShopItem("台灣造型襪", 99, 0, "印著台灣地圖的襪子")),
        Food("牛肉麵", Red, new string[0],
            new ShopItem("牛肉麵", 150, 50, "紅燒湯頭、大塊牛肉和青菜")),
        Game("彈珠台", Purple, GameType.Pachinko),
        Food("雞蛋仔", Yellow, new string[0],
            new ShopItem("雞蛋仔", 70, 15, "一顆顆泡泡形狀的蛋香鬆餅")),
        Facility("用餐區", FacilityType.Dining, Orange),
        Craft("畫糖人", Yellow,
            new ShopItem("畫糖人", 80, 0, "用麥芽糖畫出龍、鳳、蝴蝶")),
        Food("黑輪甜不辣", Blue, new string[0],
            new ShopItem("黑輪甜不辣", 50, 20, "魚漿做的台式關東煮")),
        Facility("公廁", FacilityType.Restroom, Gray),
        Food("麻糬", Pink, new string[0],
            new ShopItem("麻糬", 40, 15, "現搓麻糬沾花生粉、芝麻粉")),
        Goods("寵物用品", Green,
            new ShopItem("寵物項圈", 150, 0, "掛著小鈴鐺的項圈"),
            new ShopItem("寵物零食", 120, 0, "給家裡毛小孩的伴手禮")),
        Food("鍋貼", Orange, new string[0],
            new ShopItem("鍋貼", 60, 25, "十顆一盤，底部煎得金黃酥脆")),
        Facility("用餐區", FacilityType.Dining, Orange),
    };

    // 最右邊那排，面向老街
    public static readonly StallInfo[] BRight =
    {
        Facility("自拍打卡牆", FacilityType.PhotoWall, Pink),
        Food("棺材板", Yellow, new string[0],
            new ShopItem("棺材板", 70, 35, "炸過的厚片吐司，裡面裝濃湯海鮮")),
        Craft("人像素描", Teal,
            new ShopItem("人像素描", 300, 0, "畫家現場幫你畫一張肖像")),
        Food("烤肉串", Red, new string[0],
            new ShopItem("烤肉串", 40, 15, "炭烤豬肉串，刷上烤肉醬")),
        Food("花生捲冰淇淋", Green, new string[0],
            new ShopItem("花生捲冰淇淋", 50, 15, "花生糖刨片加冰淇淋和香菜，捲成一捲")),
        Game("射擊打靶", Red, GameType.Shooting),
        Food("東山鴨頭", Brown, new string[0],
            new ShopItem("東山鴨頭", 80, 25, "滷過再炸的鴨頭、鴨翅、豆干")),
        Goods("公仔扭蛋", Purple,
            new ShopItem("扭蛋", 100, 0, "轉一下，看會轉到什麼公仔"),
            new ShopItem("限定公仔", 350, 0, "夜市限定的珍奶公仔")),
        Food("蝦捲", Orange, new string[0],
            new ShopItem("蝦捲", 60, 20, "台南名產，炸得酥脆的蝦捲")),
        Facility("廟口", FacilityType.Temple, Red),
        Food("滷肉飯", Brown, new string[0],
            new ShopItem("滷肉飯", 40, 35, "台灣人的國民美食"),
            new ShopItem("貢丸湯", 35, 10, "新竹貢丸加芹菜")),
        Food("龍鬚糖", Yellow, new string[0],
            new ShopItem("龍鬚糖", 100, 5, "細如髮絲的手工糖，入口即化")),
        Food("仙草粉圓冰", Teal, new string[0],
            new ShopItem("仙草粉圓冰", 55, 15, "黑色仙草凍加粉圓和剉冰")),
        Facility("休息區", FacilityType.Bench, Green),
        Food("杏鮑菇", Orange, new string[0],
            new ShopItem("杏鮑菇", 70, 15, "炭烤後撒上胡椒鹽或梅粉")),
        Craft("草編童玩", Green,
            new ShopItem("草編蚱蜢", 100, 0, "用葉子現場編的蚱蜢")),
        Food("石頭烤地瓜", Purple, new string[0],
            new ShopItem("石頭烤地瓜", 60, 25, "用燒熱的石頭慢慢烤，香甜流蜜")),
        Goods("手工香皂", Pink,
            new ShopItem("茶香皂", 120, 0, "加了台灣茶的手工香皂"),
            new ShopItem("花香皂", 120, 0, "玫瑰和桂花香的手工香皂")),
        Food("青蛙下蛋", Green, new string[0],
            new ShopItem("青蛙下蛋", 45, 10, "粉圓加糖水，看起來像青蛙蛋")),
        Facility("用餐區", FacilityType.Dining, Orange),
    };

    // 四排：美食街左、美食街右（中間排）、老街左（中間排）、老街右
    static StallInfo[][] rows;
    public static StallInfo[][] Rows => rows ?? (rows = new[] { Left, Right, BLeft, BRight });

    // ---------- 老街的英文名稱 ----------

    public static string StreetBEnglish(string name)
    {
        switch (name)
        {
            // 攤位
            case "古早味柑仔店": return "Old-time Grocery";
            case "棒球九宮格": return "Baseball 9-Grid";
            case "捏麵人": return "Dough Figurines";
            case "用餐區": return "Dining Area";
            case "蔥肉捲": return "Scallion Pork Rolls";
            case "豬血糕": return "Pig Blood Cake";
            case "襪子專賣": return "Socks";
            case "牛肉麵": return "Beef Noodle Soup";
            case "彈珠台": return "Pinball (Pachinko)";
            case "雞蛋仔": return "Egg Waffles";
            case "畫糖人": return "Sugar Painting";
            case "黑輪甜不辣": return "Oden & Tempura";
            case "公廁": return "Restroom";
            case "麻糬": return "Mochi";
            case "寵物用品": return "Pet Supplies";
            case "鍋貼": return "Potstickers";
            case "自拍打卡牆": return "Photo Wall";
            case "棺材板": return "Coffin Bread";
            case "人像素描": return "Portrait Sketch";
            case "烤肉串": return "BBQ Skewers";
            case "花生捲冰淇淋": return "Peanut Ice Cream Roll";
            case "射擊打靶": return "Shooting Gallery";
            case "東山鴨頭": return "Braised Duck Head";
            case "公仔扭蛋": return "Toys & Gacha";
            case "蝦捲": return "Shrimp Rolls";
            case "廟口": return "Temple";
            case "滷肉飯": return "Braised Pork Rice";
            case "龍鬚糖": return "Dragon Beard Candy";
            case "仙草粉圓冰": return "Grass Jelly Ice";
            case "休息區": return "Rest Area";
            case "杏鮑菇": return "Grilled King Oyster Mushroom";
            case "草編童玩": return "Grass Weaving";
            case "石頭烤地瓜": return "Stone-baked Sweet Potato";
            case "手工香皂": return "Handmade Soap";
            case "青蛙下蛋": return "Frog Egg Drink";
            // 品項
            case "彈珠汽水": return "Marble Soda";
            case "古早味糖果": return "Old-school Candy";
            case "麥芽餅": return "Maltose Crackers";
            case "肉圓": return "Ba-wan (Taiwanese Meatball)";
            case "筒仔米糕": return "Tube Rice Pudding";
            case "珍奶襪": return "Bubble Tea Socks";
            case "台灣造型襪": return "Taiwan Map Socks";
            case "寵物項圈": return "Pet Collar";
            case "寵物零食": return "Pet Treats";
            case "草編蚱蜢": return "Woven Grasshopper";
            case "扭蛋": return "Gacha Capsule Toy";
            case "限定公仔": return "Limited Bubble Tea Figure";
            case "貢丸湯": return "Pork Ball Soup";
            case "茶香皂": return "Tea Soap";
            case "花香皂": return "Floral Soap";
            default: return "";
        }
    }

    // 扭蛋隨機轉出的公仔
    static readonly string[] GachaToys = { "珍奶貓公仔", "雞排狗公仔", "小籠包熊公仔", "臭豆腐兔公仔", "鳳梨酥鳥公仔", "芒果冰企鵝公仔" };
    public static string DrawGacha() => GachaToys[Random.Range(0, GachaToys.Length)];

    // 廟口的祝福
    static readonly string[] Blessings =
    {
        "神明保佑：今晚吃什麼都好吃！",
        "神明保佑：下一個遊戲會有好手氣！",
        "神明保佑：錢包平安，不會亂花錢",
        "神明保佑：身體健康，吃再多也不會胖",
        "神明保佑：考試順利，報告高分！",
    };
    public static string DrawBlessing() => Blessings[Random.Range(0, Blessings.Length)];

    public static string StreetBMethod(string stall)
    {
        switch (stall)
        {
            case "肉圓": return "Steamed then fried 蒸過再炸";
            case "筒仔米糕": case "豬血糕": return "Steamed 蒸";
            case "蔥肉捲": case "烤肉串": case "杏鮑菇": return "Charcoal-grilled 炭烤";
            case "牛肉麵": case "黑輪甜不辣": case "滷肉飯": return "Simmered in broth 熬煮";
            case "雞蛋仔": return "Baked in a mold 模具烘烤";
            case "鍋貼": return "Griddle-fried 鐵板煎";
            case "棺材板": case "蝦捲": case "東山鴨頭": return "Deep-fried 油炸";
            case "花生捲冰淇淋": return "Hand-rolled dessert 手工捲";
            case "龍鬚糖": return "Hand-pulled sugar 手拉糖";
            case "仙草粉圓冰": return "Shaved ice dessert 剉冰甜品";
            case "石頭烤地瓜": return "Baked on hot stones 石頭烘烤";
            case "青蛙下蛋": return "Hand-made drink 手作飲品";
            case "麻糬": return "Hand-made 手工現做";
            default: return "";
        }
    }
}
