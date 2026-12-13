# 星光夜市 Taiwan Night Market Walk

Unity 2022.3 第一人稱逛夜市遊戲（PC：滑鼠＋鍵盤）

## 開啟方式
1. Unity Hub → Add → 選這個資料夾（NightMarket）
2. 開啟 `Assets/Scenes/NightMarketWalk.unity`
3. 按 Play ▶

## 玩法
1. 開場先設定今晚要帶多少錢（NT$100～5000）
2. 走在夜市街上，兩條街共 40 個攤位：吃的、玩的、買的都有
3. 看著攤位按 **E**（或左鍵）進去逛，買東西會從錢包扣錢
4. 小吃都是現做的：付錢後要等老闆製作（1.5～6 秒，看進度條），做好老闆會點頭
5. 吃東西會增加「飽足度」，太飽就吃不下，走一走會慢慢消化
6. 錢花光、或走到街尾出口按 E，就會結算今晚的收穫與稱號

## 操作
| 按鍵 | 功能 |
|---|---|
| WASD / Shift | 走路 / 快走 |
| 滑鼠 | 看 |
| E 或左鍵 | 逛攤位 |
| Tab（按住） | 看包包裡的戰利品 |
| Esc | 選單（繼續逛／回家結算），商店中為離開 |

## 配置（三排攤位、兩條街、盡頭廣場）
```
          ┌──────── 盡頭廣場（燈籠塔、廣場出入口）────────┐
  [左排]  │  美食街 ↑   [中排 背對背]   ↓ 老街       │  [右排]
          └──────── 入口廣場（導覽看板、大牌樓）────────┘
```
- 玩家從**入口大牌樓**進來，入口廣場和盡頭廣場都把兩條街連起來；建議走美食街到盡頭，再轉進老街逛回來（左進右出）
- 人潮會從入口、出口、廣場出入口三個地方湧入，在兩條街之間走動
- 美食街和老街各 20 攤，總共 40 攤

## 簡介卡
買完（或老闆做好）之後會跳出簡介卡：左邊是成品的實際照片，右邊是中英文簡介。
- 簡介內容：`Assets/Scripts/ItemIntro.cs`
- 照片：`Assets/Resources/Photos`（Wikimedia Commons 與 Openverse 的創用 CC 授權照片，每張的作者與授權列在 `PHOTO_CREDITS.md`，畫面上也會顯示）

## 美食街（20 攤）
- **小吃**：豪大雞排、珍珠奶茶、臭豆腐、大腸包小腸、胡椒餅、地瓜球、蚵仔煎、鹽酥雞、烤玉米、豆花冰品、雞蛋糕、糖葫蘆、滷味
- **遊戲**：射氣球、套圈圈、撈金魚（真的金魚模型，會擺尾巴游來游去）、夾娃娃機
- **商品**：飾品小舖、刮刮樂、台灣伴手禮

## 老街（20 攤）
- **在地小吃**：肉圓、筒仔米糕、豬血糕、牛肉麵、棺材板、烤肉串、花生捲冰淇淋、滷肉飯、仙草粉圓冰、石頭烤地瓜
- **傳統手藝**：捏麵人、畫糖人
- **遊戲**：棒球九宮格、彈珠台
- **商品**：古早味柑仔店（彈珠汽水、古早味糖果、麥芽餅）、公仔扭蛋
- **公共設施**：用餐區（坐下來可以消化）、廟口（拜拜求平安）、自拍打卡牆（存截圖）、公廁

攤位、商品、價格、製作時間：`Assets/Scripts/MarketData.cs`（美食街）、`MarketDataStreetB.cs`（老街）
配置與尺寸：`Assets/Scripts/MarketLayout.cs`

## 音效
背景音樂、腳步聲、按鈕聲、付錢聲、油炸／炭烤／搖飲料／滷味的製作聲、刮刮樂刮卡聲、做好的「叮」聲，以及每個小遊戲的音效。
音效檔在 `Assets/Resources/Audio`，由 `AudioManager` 自動載入，用檔名就能播放。

## 專案結構
- `Assets/Scripts/`：遊戲程式（MarketGame 流程、PlayerWalker 移動、Stall 攤位、MarketUI 介面、三個小遊戲）
- `Assets/Editor/MarketBuilder.cs`：選單 **Night Market > Rebuild Market Scene** 可一鍵重建場景（會覆蓋手動修改）
- `Assets/ChefPrototype/`：先前的「夜市小吃攤老闆」版本原型（另一種玩法，保留參考）

## 素材來源
- 3D 模型：Kenney Food Kit、Blocky Characters（www.kenney.nl，CC0）
- 字型：Noto Sans TC（Google Fonts，SIL Open Font License）
- 音效：Kenney Audio packs（CC0）、OpenGameArt「100 CC0 SFX #2」（CC0）
- 背景音樂：OpenGameArt「Asianoriental1」（CC0）
- 簡介卡照片：Wikimedia Commons、Openverse（各自授權，見 PHOTO_CREDITS.md）
- 油炸、炭烤、氣球爆破、水花等部分音效為程式合成
