# PROGRESS — 星光夜市 NightMarket

計畫：`docs/superpowers/plans/2026-12-13-nightmarket-xr-realism.md`
備份：`~/Desktop/NightMarket_backup_1213`（2026-12-13，改造前）

## 現況數字
- 攤位：80（改造前）
- 程式碼：`Assets/Scripts` + `Assets/Editor` 共 6,827 行（改造前）
- EditMode 測試：93（另有 `SmokePlay` 跑 Play mode 截圖＋例外檢查、`SignShots` 拍招牌排版）

## 已完成
- [x] Task 1 備份、git（LFS）、Unity Test Framework
- [x] Task 2 攤位 80 → 40（每排 10）
- [x] Task 11 入口牌樓改「饒河街觀光夜市」、README 真實性依據（附來源）、Mac 版 `Builds/NightMarket.app`（啟動 25 秒 0 例外）
- [x] Task 10 老闆叫賣字幕泡泡（5 m 內、冷卻 8–14 秒、同時最多 2 個、揮手）
- [x] Task 9 熱門攤位排隊（豪大雞排、胡椒餅、珍珠奶茶、蚵仔煎；玩家點餐要多等前面人數 × 8 秒；只算真的站在隊伍裡的人）
- [x] Task 8 小遊戲改用 XR 射線＋Trigger（模擬器左鍵；彈珠台按住蓄力放開發射）
- [x] Task 7 入口導覽員 NPC（老師的 DialogueManager、TextMeshPro 中文字型、Idle/Talking）
- [x] 周邊環境獨立成 `Environment`，預留 360 實景（見 `Assets/Environment/README.md`；尚未用實際照片測過）
- [x] Task 6 場景內 UI（World Space＋射線點擊、Week 13 樣式、包包移到 Esc 選單、背景音樂關閉）
- [x] Task 5 XRPlayer 取代 PlayerWalker（XR Interaction Setup、射線＋左鍵逛攤、頭部限制在街道內）
- [x] Task 4 XR 套件：XRI 2.6.4、OpenXR 1.14.3、XR Device Simulator（Build 也會出現）、Input = Both
- [x] Task 3 Mixamo 真人（14 角色、8 動作、`Mixamo.controller`；老闆用其中 5 個，路人和排隊客人用全部 14 個；公仔攤小公仔仍是方塊人）

## 未完成
- [ ] 推上 GitHub、開 PR 合併到 main（要你用 GitHub Desktop 發布 repo）
- [ ] Windows 版輸出（確定展示電腦後，Unity Hub 加裝 Windows Build Support (Mono)）
- [ ] 小遊戲改成抓取式（目前是射線＋左鍵）
- [ ] 360 實景遠景（已預留，等你決定照片）
- [ ] Task 5 待確認：Simulator 實際操作（走路、被擋、點攤位、商店時不能走、小遊戲視角）
- [ ] Task 3 待確認：Unity Play 實測 FPS（目標 ≥ 45）

## 已知限制
- 改造前：非 XR 的鍵鼠第一人稱，人物為 Kenney 方塊人

## 已知限制（改造後）
- Mixamo 免費人物種類少，多為歐美長相；只有 5 種人物輪流用
- FPS 還沒在展示電腦實測（Mac 版能跑，數字待量）
- 模擬器面板的按鍵名稱會跟著輸入法顯示（注音輸入法時顯示ㄊㄋ…），展示前切成英文輸入法
- 路人 24 人＋熱門攤位排隊客人（12/21 加回）：單向路線（入口外 ↔ 盡頭牌樓外，不折返）；只在玩家看不到的地方出現／消失（牌樓外 2 m 地面就沒了，不能靠距離藏；看得到時就站著等）。SmokePlay 會數「眼前出現／消失」次數，目前 206 次中 0 次。12/13 使用者說的「路人走一段又回到原處」真正原因是走路動畫 Bake Into Pose（身體每輪前滑 1.45 m 再跳回），12/21 才修（`MixamoImport` 不烘進姿勢，SmokePlay 量臀部偏移 0.02 m）。排隊：還在路上的客人不算進隊伍；路過的路人（同街、還沒經過隊伍）會直接去排，附近沒人才從大牌樓外派。每位 8 秒（使用者選方案 A）。實測隊伍人數 0/1/2/3/4/5 人佔 11/19/30/25/12/2%（3 分鐘、4 倍速）：2–4 人約 67%，仍有約 3 成時間只有 0–1 人，原因是路人只有 24 個、路過的人不夠多。人物互相閃避（`CrowdSpace`：0.7 m 內被推開、前面有人放慢；終點等待時左右散開）：SmokePlay 每秒數「兩人距離 < 0.4 m」，修前 369 次（單次）→ 修後 13–18 次（三次），剩下多是排隊客人在隊尾附近擦身而過，身高統一到 1.8 m 再隨機 ±8%，七成路人隨機換衣服顏色（只換衣服部位）。人物仍只有 14 種，部分是奇幻造型（Arissa、Vampire、Vanguard、Ch24 忍者、Ch43 摔角手），使用者決定照用
- 程式碼行數（Scripts＋Editor）：7985

## 下次接續（2026-12-13 暫停）
- 分支 `ryan-xr-realism`，尚未推上 GitHub、尚未合併 main
- 待使用者：玩完整一輪 Mac 版回報問題；GitHub Desktop 發布 repo、加組員；決定展示電腦（Windows 要裝 Windows Build Support）；決定要不要 360 實景
- 已知小問題（未修）：直直往下看時開攤位，面板可能出現在背後；README 沒列模擬器其他按鍵（V 會重置裝置）
- 選單鍵是 M（Esc 被模擬器佔用）
- 12/21 修：模擬器 Shift/空白鍵＋W（推手把搖桿，2.4 m/s）若先放開 Shift，模擬器不再更新搖桿、卡在往前推，人一直衝。`XRPlayer.StickMoveAllowed`：有模擬器時只在「正在操作手把且 WASD 按著」才讓搖桿移動生效；真頭盔不受影響。
- 12/21 改：Shift 從模擬器「操作左手把」拿掉（`XR Device Simulator Controls.inputactions`），改成加速；之前按 Shift 時滑鼠變成動手把、沒辦法邊跑邊轉頭。單按 W 原本只有 0.2×5 = 1 m/s（moveSpeed 2.4 只作用在搖桿），現在走路 2.4、Shift 4 m/s（`XRPlayer.KeyboardMultiplier`）。按住操作左手把改成左 Alt（Mac 的 Option；模擬器說明面板要讀這個鍵，不能空著），或用 T 鍵／Tab 切換。
- 12/21 改：選單、說明面板、HUD 一律畫在場景物件上面（`UIOverlay`：預設 UI 材質＋ZTest Always），攤位道具比面板近時不再擋字。SmokePlay 檢查 78 個 UI 元件全部套用。另：SmokePlay 的「畫面內消失」在 40 m 隱藏距離邊緣（差一幀）不再算錯。
