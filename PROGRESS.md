# PROGRESS — 星光夜市 NightMarket

計畫：`docs/superpowers/plans/2026-12-13-nightmarket-xr-realism.md`
備份：`~/Desktop/NightMarket_backup_1213`（2026-12-13，改造前）

## 現況數字
- 攤位：80（改造前）
- 程式碼：`Assets/Scripts` + `Assets/Editor` 共 6,827 行（改造前）
- EditMode 測試：37（另有 `SmokePlay` 跑 Play mode 截圖＋例外檢查）

## 已完成
- [x] Task 1 備份、git（LFS）、Unity Test Framework
- [x] Task 2 攤位 80 → 40（每排 10）
- [x] Task 10 老闆叫賣字幕泡泡（5 m 內、冷卻 8–14 秒、同時最多 2 個、揮手）
- [x] Task 9 熱門攤位排隊（豪大雞排、胡椒餅、珍珠奶茶、蚵仔煎；玩家點餐要多等前面人數 × 2.5 秒）
- [x] Task 8 小遊戲改用 XR 射線＋Trigger（模擬器左鍵；彈珠台按住蓄力放開發射）
- [x] Task 7 入口導覽員 NPC（老師的 DialogueManager、TextMeshPro 中文字型、Idle/Talking）
- [x] 周邊環境獨立成 `Environment`，預留 360 實景（見 `Assets/Environment/README.md`；尚未用實際照片測過）
- [x] Task 6 場景內 UI（World Space＋射線點擊、Week 13 樣式、包包移到 Esc 選單、背景音樂關閉）
- [x] Task 5 XRPlayer 取代 PlayerWalker（XR Interaction Setup、射線＋左鍵逛攤、頭部限制在街道內）
- [x] Task 4 XR 套件：XRI 2.6.4、OpenXR 1.14.3、XR Device Simulator（Build 也會出現）、Input = Both
- [x] Task 3 Mixamo 真人（5 角色、8 動作、`Mixamo.controller`；路人 24 人；公仔攤小公仔仍是方塊人）

## 未完成
- [ ] Task 11（見計畫）
- [ ] Task 5 待確認：Simulator 實際操作（走路、被擋、點攤位、商店時不能走、小遊戲視角）
- [ ] Task 3 待確認：Unity Play 實測 FPS（目標 ≥ 45）

## 已知限制
- 改造前：非 XR 的鍵鼠第一人稱，人物為 Kenney 方塊人
