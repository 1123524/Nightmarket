# 星光夜市 Taiwan Night Market Walk

Unity 2022.3 XR 逛夜市遊戲（XR Interaction Toolkit；PC 展示用 XR Device Simulator，滑鼠＋鍵盤操作）

## 開啟方式（組員：Windows / Mac 都可以）
1. 安裝 **Unity 2022.3.62f3**（版本要一樣）與 **GitHub Desktop**
2. GitHub Desktop → File → Clone repository → 選這個 repo
   - **不要用網頁的 Download ZIP**：模型、貼圖、字型用 Git LFS 存，ZIP 只會拿到指標檔，打開會缺模型／粉紅色
3. Unity Hub → Add → 選 clone 下來的資料夾（第一次開要匯入素材，約 10–20 分鐘）
4. 開啟 `Assets/Scenes/NightMarketWalk.unity`，按 Play ▶（用 XR Device Simulator 操作，見下方「操作」）
5. 想跑測試：Window → General → Test Runner → EditMode → Run All（應全部通過）

注意：場景是 `MarketBuilder` 產生的，不要多人同時改 `NightMarketWalk.unity`（合併衝突無法手動解）。要改場景請改程式，再用選單 **Night Market → Rebuild Market Scene** 重建。

## 玩法
1. 開場先設定今晚要帶多少錢（NT$100～5000）
2. 走在夜市街上，兩條街共 40 個攤位：吃的、玩的、買的都有
3. 按 Tab 切到手，用射線指著攤位按**左鍵**進去逛，買東西會從錢包扣錢
4. 小吃都是現做的：付錢後要等老闆製作（1.5～6 秒，看進度條），做好老闆會點頭；熱門攤位要先排隊，前面每位客人多等 8 秒
5. 吃東西會增加「飽足度」，太飽就吃不下，走一走會慢慢消化
6. 錢花光、或走到出口按「回家結算」，就會結算今晚的收穫與稱號
7. 入口有導覽員，走近按「跟導覽員聊聊」會說明怎麼逛；經過攤位時老闆會叫賣（字幕泡泡）

## 操作（XR Device Simulator）
| 按鍵 | 功能 |
|---|---|
| Tab | 切換控制：頭 → 左手 → 右手（切到手才有射線） |
| 按住右鍵＋移動滑鼠 | 轉頭 |
| WASD | 走路（2.4 m/s） |
| 按住 Shift | 加速（4 m/s），可同時按右鍵轉頭 |
| 左鍵 | 射線點攤位、點按鈕、小遊戲射擊（彈珠台按住蓄力、放開發射） |
| M | 選單（繼續逛／回家結算／包包），商店中為離開（Esc 是模擬器的鍵，遊戲不用） |

## 配置（三排攤位、兩條街、盡頭廣場）
```
          ┌──────── 盡頭廣場（燈籠塔、廣場出入口）────────┐
  [左排]  │  美食街 ↑   [中排 背對背]   ↓ 老街       │  [右排]
          └──────── 入口廣場（導覽看板、大牌樓）────────┘
```
- 玩家從**入口大牌樓**進來，入口廣場和盡頭廣場都把兩條街連起來；建議走美食街到盡頭，再轉進老街逛回來（左進右出）
- 街上有路人（14 種 Mixamo 人物，隨機身高與衣服顏色），單向走過整條街；熱門攤位前有人排隊，點餐時會顯示前面還有幾位並要等待
- 美食街和老街各 20 攤，總共 40 攤

## 真實性依據（以饒河街觀光夜市為藍本）
| 遊戲中的設計 | 饒河夜市的實際情況 | 來源 |
|---|---|---|
| 中間一排攤位背對背，兩側各一條走道（`MarketLayout` 三排兩街） | 饒河街中央有一排攤位，兩側形成兩條走道 | [Taiwan Obsessed](https://www.taiwanobsessed.com/raohe-night-market-taipei/) |
| 入口旁的廟口 | 夜市入口旁是松山慈祐宮，夜市是在廟旁發展起來的 | [Taipei Travel](https://www.travel.taipei/en/attraction/details/490)、[Odyssey Traveller](https://www.odysseytraveller.com/articles/raohe-night-market/) |
| 胡椒餅是熱門攤位、要排隊 | 入口處慈祐宮旁的福州世祖胡椒餅每天大排長龍 | [想吃美食](https://wanteatfood.com/34895)、[海綿飽飽](https://hamibobo.tw/fuzhou-shizu-pepper-cake/) |

- 雞排、珍珠奶茶、蚵仔煎設為熱門攤位是依「台灣夜市常見排隊品項」的一般認知，沒有找到饒河夜市特定攤位的來源。
- 攤位位置、價格、店名是自己設計，不是照實際店家排列。
- 遊戲名稱仍是「星光夜市」，入口牌樓寫「饒河街觀光夜市（參考設計）」表示藍本。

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
腳步聲、按鈕聲、付錢聲、油炸／炭烤／搖飲料／滷味的製作聲、刮刮樂刮卡聲、做好的「叮」聲，以及每個小遊戲的音效。
音效檔在 `Assets/Resources/Audio`，由 `AudioManager` 自動載入，用檔名就能播放。背景音樂目前關閉（`AudioManager.PlayMusic = false`）。

## 專案結構
- `Assets/Scripts/`：遊戲程式（MarketGame 流程、XRPlayer 移動與射線、Stall 攤位、MarketUI 介面、小遊戲、StallQueue 排隊、Barker 叫賣、DialogueManager 導覽員對話）
- `Assets/Environment/`：預留 360 實景遠景（放 `Sky360.mat` 就會取代方塊大樓，見該資料夾 README）
- `Assets/Editor/Tests/`：EditMode 測試（Window > General > Test Runner）
- `Assets/Editor/MarketBuilder.cs`：選單 **Night Market > Rebuild Market Scene** 可一鍵重建場景（會覆蓋手動修改）
- `Assets/ChefPrototype/`：先前的「夜市小吃攤老闆」版本原型（另一種玩法，保留參考）

## 素材來源
- 人物與動作：Mixamo（Adobe，免費用於專案）
- 3D 模型：Kenney Food Kit；公仔用 Blocky Characters（www.kenney.nl，CC0）
- XR：Unity XR Interaction Toolkit 2.6.4 Starter Assets、XR Device Simulator
- 導覽員對話：課堂提供的 `DialogueManager`（IN309 Week 13，原檔在 `docs/teacher/`）
- 字型：Noto Sans TC（Google Fonts，SIL Open Font License）
- 音效：Kenney Audio packs（CC0）、OpenGameArt「100 CC0 SFX #2」（CC0）
- 背景音樂：OpenGameArt「Asianoriental1」（CC0）
- 簡介卡照片：Wikimedia Commons、Openverse（各自授權，見 PHOTO_CREDITS.md）
- 油炸、炭烤、氣球爆破、水花等部分音效為程式合成
