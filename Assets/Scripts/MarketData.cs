using UnityEngine;

public enum StallKind { Food, Game, Goods, Facility }
public enum FacilityType { None, Dining, Temple, PhotoWall, Restroom, Bench }
public enum GameType { None, Balloon, RingToss, Goldfish, Claw, Basketball, Pitching, Pachinko, Shooting }

[System.Serializable]
public class ShopItem
{
    public string name;
    public int price;
    public int fullness;      // 吃下去增加的飽足度（0 = 不是食物）
    public string desc;
    public float prepTime;    // 現場製作需要的秒數（0 = 直接拿走）

    public ShopItem(string name, int price, int fullness, string desc)
    {
        this.name = name;
        this.price = price;
        this.fullness = fullness;
        this.desc = desc;
        prepTime = MarketData.PrepTimeOf(name);
    }

    public bool IsFood => fullness > 0;
    public string En => MarketData.ItemEnglish(name);
    public bool IsLottery => name.StartsWith("刮刮樂");
    public bool IsFortune => name.StartsWith("求籤") || name.StartsWith("流年");
    public bool IsGacha => name == "扭蛋";

    // 製作時播放的聲音
    public string PrepSound
    {
        get
        {
            string v = PrepVerb;
            if (IsLottery) return "scratch";
            if (IsFortune) return "shake";   // 搖籤筒
            if (IsGacha) return "shake";
            if (name.Contains("素描")) return "scratch";   // 鉛筆沙沙聲
            if (v.Contains("炸") || v.Contains("煎")) return "sizzle";
            if (v.Contains("烤")) return "grill";
            if (v.Contains("調製")) return "shake";
            if (v.Contains("滷")) return "simmer";
            return "chop";
        }
    }

    // 依食物種類決定老闆在做什麼
    public string PrepVerb
    {
        get
        {
            if (IsLottery) return "幫你拿一張，自己刮刮看";
            if (IsFortune) return "老師正在幫你算命";
            if (IsGacha) return "扭蛋轉轉轉";
            if (name.Contains("捏麵")) return "老師傅捏製中";
            if (name.Contains("畫糖")) return "老師傅畫糖中";
            if (name.Contains("素描")) return "畫家作畫中";
            if (name.Contains("草編")) return "老師傅編織中";
            foreach (var k in new[] { "炸", "雞排", "鹽酥", "薯條", "地瓜球", "芋餅", "臭豆腐" })
                if (name.Contains(k)) return "下鍋油炸中";
            foreach (var k in new[] { "烤", "玉米", "香腸", "胡椒餅", "大腸" })
                if (name.Contains(k)) return "炭火烤製中";
            foreach (var k in new[] { "煎" })
                if (name.Contains(k)) return "鐵板煎製中";
            foreach (var k in new[] { "茶", "奶", "冰", "豆花" })
                if (name.Contains(k)) return "調製中";
            foreach (var k in new[] { "滷", "鴨血" })
                if (name.Contains(k)) return "滷味加熱中";
            return "製作中";
        }
    }
}

public class StallInfo
{
    public string name;
    public StallKind kind;
    public GameType game;
    public Color color;          // 遮雨棚與招牌顏色
    public string[] props;       // 櫃台上擺的食物模型（Kenney Food Kit 檔名）
    public ShopItem[] items;
    public FacilityType facility;
    public string En => MarketData.StallEnglish(name);
}

// 夜市裡的所有攤位（左右兩排各 10 攤，依順序排列）
// 小吃與價格參考台灣各大夜市常見品項
public static partial class MarketData
{
    public const int GamePrice = 50;

    // ---------- 英文名稱（給外國朋友看） ----------

    static readonly System.Collections.Generic.Dictionary<string, string> StallNames = new System.Collections.Generic.Dictionary<string, string>
    {
        { "豪大雞排", "Giant Fried Chicken" }, { "珍珠奶茶", "Bubble Tea" }, { "射氣球", "Balloon Darts" },
        { "臭豆腐", "Stinky Tofu" }, { "夜市服飾", "Clothing" }, { "大腸包小腸", "Sausage Rice Roll" },
        { "胡椒餅", "Pepper Buns" }, { "套圈圈", "Ring Toss" }, { "地瓜球", "Sweet Potato Balls" },
        { "飾品小舖", "Accessories" }, { "刈包", "Gua Bao" }, { "夜市牛排", "Steak House" },
        { "夾娃娃機", "Claw Machine" }, { "炸彈蔥油餅", "Scallion Pancakes" }, { "台灣伴手禮", "Taiwan Souvenirs" },
        { "烤魷魚", "Grilled Squid" }, { "投籃機", "Basketball Shoot" }, { "潤餅捲", "Spring Rolls" },
        { "墨鏡眼鏡", "Sunglasses" }, { "藥燉排骨", "Herbal Rib Soup" }, { "蚵仔煎", "Oyster Omelette" },
        { "鹽酥雞", "Popcorn Chicken" }, { "手機殼配件", "Phone Cases" }, { "烤玉米", "Grilled Corn" },
        { "撈金魚", "Goldfish Scooping" }, { "豆花冰品", "Tofu Pudding & Shaved Ice" }, { "雞蛋糕", "Egg Cakes" },
        { "懷舊童玩", "Retro Toys" }, { "糖葫蘆", "Candied Fruit" }, { "滷味", "Braised Snacks" },
        { "生煎包", "Pan-fried Buns" }, { "章魚燒", "Takoyaki" }, { "刮刮樂", "Scratch Cards" },
        { "鹹水雞", "Salty Chicken" }, { "檸檬愛玉", "Lemon Aiyu Jelly" }, { "大腸麵線", "Vermicelli Soup" },
        { "算命攤", "Fortune Telling" }, { "水果切盤", "Fruit Stand" }, { "包包皮件", "Bags & Wallets" },
        { "可麗餅", "Crepes" },
    };

    static readonly System.Collections.Generic.Dictionary<string, string> ItemNames = new System.Collections.Generic.Dictionary<string, string>
    {
        { "炸雞排", "Fried Chicken Cutlet" }, { "甘梅薯條", "Plum Powder Fries" }, { "珍珠奶茶", "Bubble Milk Tea" },
        { "木瓜牛奶", "Papaya Milk" }, { "冬瓜茶", "Winter Melon Tea" }, { "脆皮臭豆腐", "Crispy Stinky Tofu" },
        { "麻辣臭豆腐", "Spicy Stinky Tofu Pot" }, { "大腸包小腸", "Sausage in Sticky Rice Bun" }, { "烤香腸", "Grilled Taiwanese Sausage" },
        { "胡椒餅", "Black Pepper Bun" }, { "地瓜球", "Sweet Potato Balls" }, { "蛋黃芋餅", "Taro Cake with Egg Yolk" },
        { "刈包", "Gua Bao (Pork Belly Bun)" }, { "夜市牛排", "Sizzling Steak" }, { "炸彈蔥油餅", "Scallion Pancake with Egg" },
        { "烤魷魚", "Grilled Whole Squid" }, { "潤餅捲", "Taiwanese Spring Roll" }, { "藥燉排骨", "Herbal Pork Rib Soup" },
        { "蚵仔煎", "Oyster Omelette" }, { "蝦仁煎", "Shrimp Omelette" }, { "鹽酥雞", "Popcorn Chicken" },
        { "炸魷魚", "Fried Squid" }, { "炸四季豆", "Fried Green Beans" }, { "烤玉米", "Grilled Corn" },
        { "花生豆花", "Tofu Pudding with Peanuts" }, { "芒果冰", "Mango Shaved Ice" }, { "雞蛋糕", "Egg Cake Puffs" },
        { "車輪餅", "Wheel Cake" }, { "草莓糖葫蘆", "Candied Strawberries" }, { "棉花糖", "Cotton Candy" },
        { "綜合滷味", "Mixed Braised Snacks" }, { "鴨血豆腐", "Duck Blood & Tofu" }, { "生煎包", "Pan-fried Pork Buns" },
        { "章魚燒", "Takoyaki (Octopus Balls)" }, { "鹹水雞", "Salty Chicken" }, { "檸檬愛玉", "Lemon Aiyu Jelly" },
        { "甘蔗汁", "Sugarcane Juice" }, { "大腸麵線", "Intestine Vermicelli" }, { "水果切盤", "Fresh Fruit Plate" },
        { "草莓可麗餅", "Strawberry Crepe" }, { "巧克力香蕉可麗餅", "Chocolate Banana Crepe" },
        { "台灣T恤", "Taiwan T-shirt" }, { "藍白拖", "Blue & White Slippers" }, { "漁夫帽", "Bucket Hat" },
        { "編織手鍊", "Woven Bracelet" }, { "造型髮夾", "Bear Hair Clip" }, { "珍奶耳環", "Bubble Tea Earrings" },
        { "鳳梨酥", "Pineapple Cake" }, { "牛軋糖", "Nougat Candy" }, { "高山茶葉", "High Mountain Tea" },
        { "墨鏡", "Sunglasses" }, { "派對眼鏡", "Party Glasses" }, { "手機殼", "Phone Case" }, { "充電線", "Charging Cable" },
        { "竹蜻蜓", "Bamboo Dragonfly" }, { "陀螺", "Spinning Top" }, { "泡泡槍", "Bubble Gun" },
        { "零錢包", "Coin Purse" }, { "側背包", "Crossbody Bag" },
        { "刮刮樂 $100", "Scratch Card $100" }, { "刮刮樂 $200", "Scratch Card $200" },
        { "求籤解籤", "Fortune Sticks" }, { "流年運勢", "Yearly Fortune Reading" },
    };

    public static string StallEnglish(string name) => StallNames.TryGetValue(name, out string en) ? en : StreetBEnglish(name);
    public static string ItemEnglish(string name) => ItemNames.TryGetValue(name, out string en) ? en : StreetBEnglish(name);

    // 料理方式（英文＋中文），讓外國朋友知道是怎麼做的
    public static string CookingMethod(string stall)
    {
        switch (stall)
        {
            case "豪大雞排": case "鹽酥雞": case "臭豆腐": case "地瓜球": return "Deep-fried 油炸";
            case "大腸包小腸": case "烤玉米": case "烤魷魚": return "Charcoal-grilled 炭烤";
            case "胡椒餅": return "Baked in a clay oven 炭爐烘烤";
            case "蚵仔煎": case "炸彈蔥油餅": case "夜市牛排": case "生煎包": return "Griddle-fried 鐵板煎";
            case "藥燉排骨": case "大腸麵線": case "滷味": return "Simmered in broth 熬煮";
            case "刈包": return "Steamed bun 蒸";
            case "珍珠奶茶": case "檸檬愛玉": return "Hand-shaken drinks 手搖飲";
            case "豆花冰品": return "Shaved ice dessert 剉冰甜品";
            case "雞蛋糕": case "章魚燒": case "可麗餅": return "Baked in a mold 模具烘烤";
            case "糖葫蘆": return "Sugar-coated 裹糖衣";
            case "水果切盤": case "潤餅捲": case "鹹水雞": return "Freshly made 現切現做";
            default: return StreetBMethod(stall);
        }
    }

    // 每樣小吃的製作時間（秒）
    // 用到才建立（攤位資料分在兩個檔案，靜態初始化順序不保證）
    static System.Collections.Generic.Dictionary<string, float> prepTimes;
    static System.Collections.Generic.Dictionary<string, float> PrepTimes => prepTimes ?? (prepTimes = BuildPrepTimes());

    static System.Collections.Generic.Dictionary<string, float> BuildPrepTimes() => new System.Collections.Generic.Dictionary<string, float>
    {
        { "炸雞排", 6f }, { "甘梅薯條", 3f },
        { "珍珠奶茶", 3f }, { "木瓜牛奶", 3f }, { "冬瓜茶", 1.5f },
        { "脆皮臭豆腐", 5f }, { "麻辣臭豆腐", 5f },
        { "大腸包小腸", 4f }, { "烤香腸", 3f },
        { "胡椒餅", 4f },
        { "地瓜球", 3f }, { "蛋黃芋餅", 3f },
        { "蚵仔煎", 5f }, { "蝦仁煎", 5f },
        { "鹽酥雞", 5f }, { "炸魷魚", 6f }, { "炸四季豆", 3f },
        { "烤玉米", 5f },
        { "花生豆花", 2f }, { "芒果冰", 4f },
        { "雞蛋糕", 4f }, { "車輪餅", 3f },
        { "草莓糖葫蘆", 2f }, { "棉花糖", 3f },
        { "綜合滷味", 5f }, { "鴨血豆腐", 3f },
        { "刈包", 3f }, { "夜市牛排", 6f }, { "炸彈蔥油餅", 4f }, { "生煎包", 4f }, { "章魚燒", 4f },
        { "鹹水雞", 3f }, { "檸檬愛玉", 2f }, { "甘蔗汁", 2f },
        { "刮刮樂 $100", 2.5f }, { "刮刮樂 $200", 2.5f },
        { "烤魷魚", 5f }, { "藥燉排骨", 4f }, { "大腸麵線", 3f }, { "潤餅捲", 3f },
        { "水果切盤", 2f }, { "草莓可麗餅", 4f }, { "巧克力香蕉可麗餅", 4f },
        { "求籤解籤", 4f }, { "流年運勢", 5f },
        // 老街
        { "肉圓", 3f }, { "筒仔米糕", 2f }, { "蔥肉捲", 4f }, { "豬血糕", 2f }, { "牛肉麵", 5f },
        { "雞蛋仔", 4f }, { "黑輪甜不辣", 3f }, { "麻糬", 2f }, { "鍋貼", 5f }, { "棺材板", 4f }, { "烤肉串", 4f },
        { "花生捲冰淇淋", 3f }, { "東山鴨頭", 3f }, { "蝦捲", 4f }, { "滷肉飯", 1.5f }, { "貢丸湯", 1f }, { "龍鬚糖", 3f },
        { "仙草粉圓冰", 2f }, { "杏鮑菇", 4f }, { "石頭烤地瓜", 1.5f }, { "青蛙下蛋", 1.5f },
        { "捏麵人", 6f }, { "畫糖人", 5f }, { "人像素描", 8f }, { "草編蚱蜢", 4f }, { "扭蛋", 2f },
    };

    // 算命結果
    static readonly string[] Fortunes =
    {
        "大吉｜今晚吃什麼都好吃，買什麼都划算！",
        "大吉｜財運亨通，刮刮樂可以再試一次",
        "中吉｜會遇到很好吃的小吃，記得多走幾攤",
        "中吉｜朋友會請你喝一杯珍奶",
        "小吉｜錢包要顧好，衝動購物要三思",
        "小吉｜套圈圈的時候手要穩",
        "末吉｜小心吃太飽，走一走再吃",
        "平｜平平順順，開心最重要",
    };

    public static string DrawFortune() => Fortunes[Random.Range(0, Fortunes.Length)];

    // 刮刮樂：隨機開出獎金（多數時候不會中）
    public static int DrawLottery(int price)
    {
        float r = Random.value;
        if (r < 0.01f) return price * 20;
        if (r < 0.05f) return price * 5;
        if (r < 0.2f) return price * 2;
        if (r < 0.45f) return price;
        return 0;
    }

    public static float PrepTimeOf(string itemName) =>
        PrepTimes.TryGetValue(itemName, out float t) ? t : 0f;

    static StallInfo Food(string name, Color c, string[] props, params ShopItem[] items) =>
        new StallInfo { name = name, kind = StallKind.Food, color = c, props = props, items = items };

    static StallInfo Goods(string name, Color c, params ShopItem[] items) =>
        new StallInfo { name = name, kind = StallKind.Goods, color = c, props = new string[0], items = items };

    static StallInfo Game(string name, Color c, GameType g) =>
        new StallInfo { name = name, kind = StallKind.Game, game = g, color = c, props = new string[0], items = new ShopItem[0] };

    static Color Red => new Color(0.85f, 0.15f, 0.12f);
    static Color Yellow => new Color(0.95f, 0.75f, 0.12f);
    static Color Green => new Color(0.15f, 0.6f, 0.3f);
    static Color Blue => new Color(0.15f, 0.4f, 0.8f);
    static Color Orange => new Color(0.95f, 0.45f, 0.1f);
    static Color Pink => new Color(0.9f, 0.35f, 0.6f);
    static Color Purple => new Color(0.5f, 0.25f, 0.75f);
    static Color Teal => new Color(0.1f, 0.6f, 0.6f);

    public static readonly StallInfo[] Left =
    {
        Food("豪大雞排", Red, new[] { "meat-cooked", "meat-cooked", "fries" },
            new ShopItem("炸雞排", 90, 40, "比臉還大的招牌雞排，外酥內嫩"),
            new ShopItem("甘梅薯條", 50, 20, "撒上酸甜梅粉的薯條")),
        Food("珍珠奶茶", Teal, new[] { "frappe", "soda-glass", "cup-tea" },
            new ShopItem("珍珠奶茶", 60, 10, "台灣之光，QQ 的黑糖珍珠"),
            new ShopItem("木瓜牛奶", 65, 10, "濃郁香甜的夜市經典飲品"),
            new ShopItem("冬瓜茶", 35, 5, "古早味消暑飲料")),
        Game("射氣球", Pink, GameType.Balloon),
        Food("臭豆腐", Green, new[] { "pot-stew", "bowl-broth", "bowl" },
            new ShopItem("脆皮臭豆腐", 70, 30, "外酥內軟，配上台式泡菜"),
            new ShopItem("麻辣臭豆腐", 90, 30, "麻辣湯頭加鴨血")),
        Goods("夜市服飾", Purple,
            new ShopItem("台灣T恤", 250, 0, "印著「台灣」大字的紀念 T 恤"),
            new ShopItem("藍白拖", 120, 0, "台灣人的國民拖鞋"),
            new ShopItem("漁夫帽", 180, 0, "最近很流行的漁夫帽")),
        Food("大腸包小腸", Yellow, new[] { "hot-dog", "sausage", "corn-dog" },
            new ShopItem("大腸包小腸", 65, 35, "糯米腸夾烤香腸，台式熱狗堡"),
            new ShopItem("烤香腸", 40, 20, "炭烤蒜味香腸")),
        Food("胡椒餅", Orange, new[] { "loaf-round", "loaf-round", "rice-ball" },
            new ShopItem("胡椒餅", 60, 30, "炭爐現烤，肉汁燙口要小心")),
        Game("套圈圈", Blue, GameType.RingToss),
        Food("地瓜球", Yellow, new[] { "donut", "cookie", "donut" },
            new ShopItem("地瓜球", 40, 15, "QQ 空心的地瓜球"),
            new ShopItem("蛋黃芋餅", 45, 20, "芋泥包鹹蛋黃")),
        Goods("飾品小舖", Pink,
            new ShopItem("編織手鍊", 150, 0, "手工編織的幸運手鍊"),
            new ShopItem("造型髮夾", 80, 0, "可愛的小熊髮夾"),
            new ShopItem("珍奶耳環", 199, 0, "珍珠奶茶造型耳環")),
        Food("刈包", Green, new[] { "sandwich", "burger", "sandwich" },
            new ShopItem("刈包", 60, 30, "台式漢堡，夾滷肉、酸菜和花生粉")),
        Food("夜市牛排", Red, new[] { "meat-cooked", "plate", "egg-cooked" },
            new ShopItem("夜市牛排", 180, 50, "鐵板上桌滋滋叫，附麵和荷包蛋")),
        Game("夾娃娃機", Pink, GameType.Claw),
        Food("炸彈蔥油餅", Orange, new[] { "pancakes", "egg-cooked", "pancakes" },
            new ShopItem("炸彈蔥油餅", 50, 25, "蛋黃流出來的酥脆蔥油餅")),
        Goods("台灣伴手禮", Yellow,
            new ShopItem("鳳梨酥", 250, 0, "一盒十二入，送禮自用兩相宜"),
            new ShopItem("牛軋糖", 200, 0, "奶香濃郁的花生牛軋糖"),
            new ShopItem("高山茶葉", 350, 0, "阿里山高山烏龍茶")),
        Food("烤魷魚", Blue, new[] { "skewer", "fish", "skewer" },
            new ShopItem("烤魷魚", 150, 25, "整隻碳烤，刷上甜辣醬")),
        Game("投籃機", Orange, GameType.Basketball),
        Food("潤餅捲", Green, new[] { "sub", "cabbage", "sub" },
            new ShopItem("潤餅捲", 60, 25, "高麗菜、豆芽、花生粉一起捲")),
        Goods("墨鏡眼鏡", Teal,
            new ShopItem("墨鏡", 150, 0, "夜市也要很有型"),
            new ShopItem("派對眼鏡", 99, 0, "超大愛心造型眼鏡")),
        Food("藥燉排骨", Red, new[] { "pot-stew", "bowl-soup", "meat-ribs" },
            new ShopItem("藥燉排骨", 90, 30, "中藥湯頭燉到軟爛的排骨")),
    };

    public static readonly StallInfo[] Right =
    {
        Food("蚵仔煎", Blue, new[] { "egg-cooked", "pan", "egg-cooked" },
            new ShopItem("蚵仔煎", 75, 30, "鮮蚵加地瓜粉，淋上甜辣醬"),
            new ShopItem("蝦仁煎", 85, 30, "換成彈牙的蝦仁")),
        Food("鹽酥雞", Red, new[] { "skewer", "skewer-vegetables", "fries" },
            new ShopItem("鹽酥雞", 80, 30, "九層塔一起炸，香氣十足"),
            new ShopItem("炸魷魚", 100, 25, "整隻酥炸的魷魚"),
            new ShopItem("炸四季豆", 40, 10, "撒胡椒鹽的四季豆")),
        Goods("手機殼配件", Teal,
            new ShopItem("手機殼", 199, 0, "各種可愛圖案的手機殼"),
            new ShopItem("充電線", 100, 0, "出門必備的備用充電線")),
        Food("烤玉米", Orange, new[] { "corn", "corn", "corn" },
            new ShopItem("烤玉米", 60, 20, "刷上醬料慢慢烤的焦香玉米")),
        Game("撈金魚", Teal, GameType.Goldfish),
        Food("豆花冰品", Purple, new[] { "bowl", "ice-cream-cup", "sundae" },
            new ShopItem("花生豆花", 45, 15, "綿密豆花加花生"),
            new ShopItem("芒果冰", 120, 20, "滿滿芒果的夏日剉冰")),
        Food("雞蛋糕", Yellow, new[] { "cupcake", "pancakes", "waffle" },
            new ShopItem("雞蛋糕", 50, 15, "一包十顆的小雞造型雞蛋糕"),
            new ShopItem("車輪餅", 25, 15, "紅豆或奶油口味")),
        Goods("懷舊童玩", Green,
            new ShopItem("竹蜻蜓", 50, 0, "雙手一搓就會飛"),
            new ShopItem("陀螺", 80, 0, "古早味木頭陀螺"),
            new ShopItem("泡泡槍", 150, 0, "按下去就噴出好多泡泡")),
        Food("糖葫蘆", Red, new[] { "strawberry", "lollypop", "strawberry" },
            new ShopItem("草莓糖葫蘆", 60, 10, "裹上糖衣的草莓串"),
            new ShopItem("棉花糖", 40, 5, "像雲朵一樣的棉花糖")),
        Food("滷味", Orange, new[] { "pot-stew", "skewer-vegetables", "bowl-broth" },
            new ShopItem("綜合滷味", 100, 35, "自己挑料的台式滷味"),
            new ShopItem("鴨血豆腐", 50, 15, "滷到入味的鴨血和豆腐")),
        Food("生煎包", Blue, new[] { "steamer", "dim-sum", "dim-sum" },
            new ShopItem("生煎包", 60, 25, "一份四顆，咬下去會爆汁")),
        Food("章魚燒", Purple, new[] { "rice-ball", "rice-ball", "rice-ball" },
            new ShopItem("章魚燒", 60, 20, "六顆一盒，柴魚片在上面跳舞")),
        Goods("刮刮樂", Yellow,
            new ShopItem("刮刮樂 $100", 100, 0, "刮刮看！最高可中 NT$2000"),
            new ShopItem("刮刮樂 $200", 200, 0, "刮刮看！最高可中 NT$4000")),
        Food("鹹水雞", Teal, new[] { "meat-ribs", "broccoli", "corn" },
            new ShopItem("鹹水雞", 120, 30, "雞肉配青菜，清爽又涮嘴")),
        Food("檸檬愛玉", Green, new[] { "lemon", "glass", "lemon-half" },
            new ShopItem("檸檬愛玉", 50, 10, "酸酸甜甜的消暑飲品"),
            new ShopItem("甘蔗汁", 45, 10, "現榨的甘蔗汁")),
        Food("大腸麵線", Orange, new[] { "bowl-soup", "bowl", "chopstick" },
            new ShopItem("大腸麵線", 70, 25, "加蒜泥和香菜的大腸麵線")),
        Goods("算命攤", Purple,
            new ShopItem("求籤解籤", 100, 0, "搖一支籤，老師幫你解"),
            new ShopItem("流年運勢", 200, 0, "看看今年的運勢如何")),
        Food("水果切盤", Pink, new[] { "watermelon", "pineapple", "strawberry" },
            new ShopItem("水果切盤", 80, 10, "西瓜、鳳梨、芭樂一盒")),
        Goods("包包皮件", Yellow,
            new ShopItem("零錢包", 120, 0, "可愛動物造型零錢包"),
            new ShopItem("側背包", 390, 0, "逛夜市剛好用的小側背包")),
        Food("可麗餅", Yellow, new[] { "ice-cream-cne", "pancakes", "strawberry" },
            new ShopItem("草莓可麗餅", 70, 20, "酥脆餅皮包草莓和鮮奶油"),
            new ShopItem("巧克力香蕉可麗餅", 70, 20, "香蕉加巧克力醬")),
    };

    public static int CheapestPrice
    {
        get
        {
            int min = GamePrice;
            foreach (var list in Rows)
                foreach (var s in list)
                    foreach (var i in s.items) min = Mathf.Min(min, i.price);
            return min;
        }
    }
}
