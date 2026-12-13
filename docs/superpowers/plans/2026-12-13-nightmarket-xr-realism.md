# 星光夜市 XR 化與真實感改造 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 把 `~/Desktop/NightMarket` 從鍵鼠第一人稱遊戲改成 IN309 規格的 XR 專案（PC 上用 XR Device Simulator 展示），攤位砍半、換成 Mixamo 真人、加入以饒河夜市為藍本的導覽員對話、排隊與叫賣。

**Architecture:** 場景完全由 `Assets/Editor/MarketBuilder.cs` 程式產生（不手動編輯場景），所有改動都改 builder 或執行期腳本，再用 batchmode 重建。玩家改成 XRI Starter Assets 的 `XR Origin (XR Rig)`，加上新的 `XRPlayer` 元件，提供舊 `PlayerWalker` 給 `MarketGame`/`MarketUI` 用的同一組成員。純邏輯（資料、配置、排隊、叫賣、UI 擺位）抽成靜態函式或純 C# 類別，用 EditMode 測試；XR 操作用 Simulator 手動驗收。

**Tech Stack:** Unity 2022.3.62f3、Built-in Render Pipeline、XR Interaction Toolkit 2.6.4、OpenXR 1.14.3、Unity Test Framework 1.1.33、Mixamo FBX（Humanoid）、Git + Git LFS + GitHub Desktop。

**Spec:** 本對話中與使用者確認的需求（2026-12-13），摘要如下，無另外的 spec 檔：
- 分組專案，使用者是 GitHub leader，全部改動由使用者負責
- 展示用 PC（XR Device Simulator），系統未定 → 先輸出 Mac 版，Windows 之後再說
- 攤位 76 → 40，每排 10 攤（清單見 Task 2）
- 人物換成 `~/Desktop/Mixamo` 的 5 個角色與 9 個動作
- 真實性：饒河夜市藍本＋熱門攤位排隊＋老闆叫賣字幕泡泡；**不做**真實錄音、不改價格
- 老師規格：`~/Desktop/IN309 Week 14 – Play on Desktop PC.pdf`（優先）
- 涵蓋 Week 13（`~/Desktop/IN309 Week 13 – UI & Dialogue System with NPC (Full Version Updated).pdf`）檢查清單：圓角＋藍外框面板、按鈕被射線指到變藍、NPC 待機且走近才出現 Talk 按鈕、打字效果、講話時播 Talking 動作 → 入口放「夜市導覽員」NPC（Task 7）

## Global Constraints

- Unity 版本固定 `2022.3.62f3`；不切 URP，維持 Built-in RP
- 套件版本對齊老師的 Week 13 專案 `~/Desktop/VR_Puzzle_Room`：`com.unity.xr.interaction.toolkit` `2.6.4`、`com.unity.xr.openxr` `1.14.3`、`com.unity.test-framework` `1.1.33`
- XR 設定照 PDF 1.2–1.3：PC（Standalone）分頁 **OpenXR 不勾**；XRI → **Use XR Device Simulator in scenes 勾**；**Instantiate In Editor Only 不勾**
- `Player Settings → Active Input Handling` 設為 **Both**（舊程式用 `UnityEngine.Input`，XRI 需要 Input System）
- 遊戲操作**不可綁定**模擬器佔用的鍵：`Tab`（切換頭/手）、`Q`/`E`（上下移動）、`G`（Grip）、`T`/`Y`、`Space`、`Shift`、`WASD`、滑鼠右鍵。攤位互動一律用射線＋左鍵（Trigger）
- 場景只能由 `MarketBuilder.Build()` 產生；**不要在 Unity 裡手動改 `NightMarketWalk.unity`**（重建會覆蓋）
- 專案路徑和新增檔名只用 ASCII、不含空白
- 執行 batchmode（測試、重建、輸出）前，**Unity 必須關閉**；先請使用者關掉 Unity
- 文字內容（叫賣、說明）用繁體中文；README 的事實性敘述要附來源連結
- 每個 Task 完成都要更新 `PROGRESS.md`（現況數字、已完成、未完成、已知限制）
- `Assets/Scripts/DialogueManager.cs` 是**老師提供的程式，從 `docs/teacher/DialogueManager_for_NPC.cs` 逐字複製、不修改**（桌面上的 `~/Desktop/DialogueManager.cs` 是 Part 2 舊版，不要用）。需要不同行為時在外面另寫元件，不改它
- 面板與按鈕樣式照 Week 13：背景 `UISprite`、Image Type `Sliced`、深藍底、`Outline` 天藍色 Effect Distance `(20, -20)`；按鈕 Normal 白、Highlighted 天藍、Pressed 綠

### 共用指令

```bash
UNITY=/Applications/Unity/Hub/Editor/2022.3.62f3/Unity.app/Contents/MacOS/Unity
PROJ=~/Desktop/NightMarket
# EditMode 測試（結果寫到 scratchpad；exit code 0 = 全過）
$UNITY -batchmode -nographics -projectPath $PROJ -runTests -testPlatform EditMode \
  -testResults /private/tmp/claude-501/s/142534153022/scratchpad/results.xml -logFile -
# 重建場景
$UNITY -batchmode -quit -projectPath $PROJ -executeMethod MarketBuilder.Build -logFile -
# 重建＋截圖預覽（輸出位置見 BuildAndPreview）
$UNITY -batchmode -quit -projectPath $PROJ -executeMethod MarketBuilder.BuildAndPreview -logFile -
```

## Review Focus

1. **模擬器按鍵衝突**：玩家在 Simulator 按 `Tab`/`E`/`Q`，不應觸發任何遊戲功能（包包、逛攤、選單）。→ Task 6 Step 1 加 `KeyBindingTests.NoGameplayKeyOverlapsSimulator`。
2. **頭部走出可走範圍**：Simulator 的 WASD 直接平移 HMD，會繞過 CharacterController；頭不能穿進攤位或建築。→ Task 5 的 `OriginCorrection` 測試。
3. **商店／小遊戲中還能走動**：打開攤位或小遊戲時，玩家應該不能移動，關掉後恢復。→ Task 5 手動驗收第 4 項＋`XRPlayer.SetLocomotion` 在 `OnDisable` 呼叫。
4. **排隊人數溢出或卡死**：隊伍滿了 NPC 不能再加入；排在第一位的 NPC 一定會在 `SecondsPerCustomer` 內離開。→ Task 9 的 `StallQueueTests`。
5. **面板出現在背後或貼臉**：玩家低頭或抬頭時打開攤位，面板仍在視線水平方向前方 1.4 m。→ Task 6 的 `PanelPlacementTests`。

---

### Task 1: 備份、git、測試框架

**Files:**
- Create: `~/Desktop/NightMarket_backup_1213/`（整個專案複製）
- Create: `.gitignore`、`.gitattributes`、`PROGRESS.md`
- Modify: `Packages/manifest.json`（加 `"com.unity.test-framework": "1.1.33"`）
- Create: `Assets/Editor/Tests/MarketDataTests.cs`

**Interfaces:**
- Produces: 可執行的 EditMode 測試（後續 Task 的測試都放 `Assets/Editor/Tests/`，屬於 `Assembly-CSharp-Editor`，能直接引用遊戲腳本）

- [ ] **Step 1: 請使用者關掉 Unity，再備份**

Run: `pgrep -f "Unity.app/Contents/MacOS/Unity" || cp -R ~/Desktop/NightMarket ~/Desktop/NightMarket_backup_1213 && du -sh ~/Desktop/NightMarket_backup_1213`
Expected: 約 222M。

- [ ] **Step 2: 安裝 Git LFS，初始化 repo**

```bash
brew install git-lfs && cd ~/Desktop/NightMarket && git init -b main && git lfs install
```

`.gitignore`：Unity 標準（`[Ll]ibrary/ [Tt]emp/ [Oo]bj/ [Bb]uild/ [Bb]uilds/ [Ll]ogs/ [Uu]ser[Ss]ettings/ *.csproj *.sln .DS_Store`）。
`.gitattributes`：`*.fbx *.png *.jpg *.jpeg *.wav *.ogg *.mp3 *.ttf *.otf *.tga` 走 `filter=lfs diff=lfs merge=lfs -text`。`*.unity`、`*.prefab`、`*.asset`、`*.controller` **不要**放 LFS（要能 diff）。

- [ ] **Step 3: 寫 smoke test**

```csharp
// Assets/Editor/Tests/MarketDataTests.cs
public class MarketDataTests
{
    [Test] public void Rows_HasFourRows() => Assert.AreEqual(4, MarketData.Rows.Length);
}
```

- [ ] **Step 4: 加入 test-framework，跑測試**

Run: 共用指令的 EditMode 測試
Expected: exit code 0，`results.xml` 有 `passed="1"`。若測試沒被發現（`total="0"`），改成建立 `Assets/Scripts/NightMarket.asmdef` 和測試 asmdef 引用它，再跑一次。

- [ ] **Step 5: 寫 `PROGRESS.md` 初版，第一次 commit**

PROGRESS.md 記錄：76 攤現況、`Scripts`＋`Editor` 6,827 行、測試 1 個、本計畫路徑。

```bash
git add -A && git commit -m "chore: init repo with LFS and test framework"
```

- [ ] **Step 6: 交給使用者用 GitHub Desktop 發佈**

給使用者的步驟：GitHub Desktop → File → Add Local Repository → 選 `~/Desktop/NightMarket` → Publish repository（勾 Keep this code private）→ 網頁 Settings → Collaborators 邀請組員（老師 PDF STEP 1）。之後每個 Task 在自己的分支做（例如 `ryan-stalls`），完成開 PR 合併。

---

### Task 2: 攤位砍半（76 → 40）

**Files:**
- Modify: `Assets/Scripts/MarketData.cs`（`Left`、`Right` 陣列）
- Modify: `Assets/Scripts/MarketDataStreetB.cs`（`BLeft`、`BRight` 陣列）
- Modify: `README.md`（攤位清單與數量）
- Test: `Assets/Editor/Tests/MarketDataTests.cs`

**Interfaces:**
- Produces: `MarketData.Rows` 四排各 10 攤，順序如下；`MarketLayout.StallsPerRow == 10`

- [ ] **Step 1: 寫失敗測試**

```csharp
static readonly string[][] Expected =
{
    new[] { "豪大雞排","珍珠奶茶","射氣球","臭豆腐","大腸包小腸","胡椒餅","套圈圈","地瓜球","飾品小舖","夾娃娃機" },
    new[] { "蚵仔煎","鹽酥雞","烤玉米","撈金魚","豆花冰品","雞蛋糕","糖葫蘆","滷味","刮刮樂","台灣伴手禮" },
    new[] { "古早味柑仔店","肉圓","棒球九宮格","筒仔米糕","用餐區","豬血糕","牛肉麵","彈珠台","黑輪甜不辣","公廁" },
    new[] { "自拍打卡牆","棺材板","烤肉串","花生捲冰淇淋","公仔扭蛋","廟口","滷肉飯","仙草粉圓冰","休息區","石頭烤地瓜" },
};
[Test] public void Rows_MatchKeepList() { for (int r = 0; r < 4; r++) CollectionAssert.AreEqual(Expected[r], MarketData.Rows[r].Select(s => s.name).ToArray()); }
[Test] public void StallsPerRow_IsTen() => Assert.AreEqual(10, MarketLayout.StallsPerRow);
[Test] public void NoBasketballOrShooting() => Assert.IsFalse(MarketData.Rows.SelectMany(r => r).Any(s => s.game == GameType.Basketball || s.game == GameType.Shooting));
```

- [ ] **Step 2: 跑測試確認失敗**（`Rows_MatchKeepList` 失敗）

- [ ] **Step 3: 從四個陣列刪掉不在清單的項目**（只刪除、不改內容）。`台灣伴手禮` 從 `Left` 搬到 `Right` 最後一個。`BasketballGame.cs`、`ShootingGame.cs` 保留不刪（builder 的 switch 仍會引用）。

- [ ] **Step 4: 跑測試確認全過**

- [ ] **Step 5: 重建場景＋預覽截圖，人工檢查**

Run: 共用指令 `BuildAndPreview`
Expected: log 無 error；截圖中街道長度約為原來一半、盡頭廣場跟著往前移。

- [ ] **Step 6: 更新 README 攤位章節（改成 40 攤、更正原本誤寫的 80 攤），commit**

```bash
git commit -am "feat: cut stalls from 76 to 40"
```

---

### Task 3: 換成 Mixamo 人物

**Files:**
- Create: `Assets/ThirdParty/Mixamo/Characters/`：從 `~/Desktop/Mixamo/characters/` 複製並改名 `Char_Ch02.fbx`、`Char_Ch06.fbx`、`Char_Ch08.fbx`、`Char_Ch38.fbx`、`Char_Peasant.fbx`
- Create: `Assets/ThirdParty/Mixamo/Animations/`：`Anim_Walking.fbx`（來自 `Peasant Man@Walking.fbx`）、`Anim_Idle.fbx`、`Anim_LookAround.fbx`、`Anim_SadIdle.fbx`、`Anim_Sitting.fbx`、`Anim_Greeting.fbx`（Standing Greeting）、`Anim_HeadNod.fbx`（Hard Head Nod）、`Anim_Talking.fbx`。`Start Walking` 不用。
- Create: `Assets/Editor/MixamoImport.cs`（`AssetPostprocessor`）
- Create: `Assets/Editor/MixamoAnimatorBuilder.cs`
- Create: `Assets/Animations/Mixamo.controller`（由 builder 產生）
- Modify: `Assets/Editor/MarketBuilder.cs:13-16,38,68-69,259-275`、`Assets/Scripts/MarketCrowd.cs:6-8`
- Test: `Assets/Editor/Tests/MixamoTests.cs`

**Interfaces:**
- Produces: `Mixamo.controller` 參數 `Walking`(bool)、`Happy`(trigger)、`Greet`(trigger)；狀態 `Idle`（預設）、`Walk`、`Nod`、`Greeting`、`LookAround`。`Happy` 沿用既有名稱，`MarketGame.cs:212` 不用改
- Produces: `MixamoAnimatorBuilder.Build()`（`[MenuItem("Night Market/Build Mixamo Animator")]`，也被 `MarketBuilder.Build()` 開頭呼叫）

- [ ] **Step 1: 寫失敗測試**

```csharp
[Test] public void Characters_AreHumanoidWithValidAvatar()  // 5 個 Char_*.fbx：ModelImporter.animationType == Humanoid，且 avatar.isValid
[Test] public void LoopingClips_LoopTimeOn()                 // Walking/Idle/LookAround/SadIdle/Sitting/Talking：clip.isLooping == true
[Test] public void OneShotClips_LoopTimeOff()                // Greeting/HeadNod：isLooping == false
[Test] public void Controller_HasParameters()                // Mixamo.controller 有 Walking(Bool)、Happy(Trigger)、Greet(Trigger)
```

- [ ] **Step 2: 跑測試確認失敗**

- [ ] **Step 3: 複製 FBX；實作 `MixamoImport`**

路徑在 `Assets/ThirdParty/Mixamo/` 下的模型：`animationType = Humanoid`、`avatarSetup = CreateFromThisModel`。貼圖抽出（講義 3.3.2 的 Extract Textures）：在 `OnPostprocessModel` 之後用 `EditorApplication.delayCall` 對每個 `Char_*.fbx` 呼叫 `ModelImporter.ExtractTextures("Assets/ThirdParty/Mixamo/Characters/Textures")` 再 `AssetDatabase.ImportAsset` 重新匯入；只設 `materialLocation` 不會抽出貼圖，人物會全粉紅。測試加 `Characters_TexturesExtracted`：`Textures` 資料夾至少有 5 張圖。Animations 資料夾的 clip：依上面清單設 `loopTime`；`Walking` 另設 `lockRootPositionXZ = true`（已是 In Place，保險）。

- [ ] **Step 4: 實作 `MixamoAnimatorBuilder.Build()`**，產生 controller：`Walking` true → Walk、false → Idle；`Happy` → Nod → 播完回 Idle；`Greet` → Greeting → 播完回 Idle。

- [ ] **Step 5: 跑測試確認全過**

- [ ] **Step 6: 改 builder 與人潮**

`CharDir` 改成 Mixamo 資料夾、載入 5 個 `Char_*.fbx`；`ControllerPath` 改 `Mixamo.controller`；`Character()` 和 `MarketCrowd.characterScale` 的縮放從 `0.62` 改 `1.0`；`MarketCrowd.count` 從 40 改 **24**。

- [ ] **Step 7: 重建＋預覽，人工檢查**

Expected：人物身高約 1.6–1.8 m（和櫃台 1 m 比例正常）、貼圖不是粉紅色、老闆站在櫃台後面、路人走路腳不滑步。用使用者的 Mac 在 Unity 按 Play，Stats 視窗 FPS ≥ 45；不到就把 `count` 降到 16 並記入 PROGRESS 已知限制。

- [ ] **Step 8: Commit**（FBX 走 LFS：`git lfs ls-files` 應列出 13 個 fbx）

---

### Task 4: 安裝 XR 套件與設定

**Files:**
- Modify: `Packages/manifest.json`（加 XRI `2.6.4`、OpenXR `1.14.3`）
- Create: 從 `~/Desktop/VR_Puzzle_Room` 複製（含 `.meta`，保留 GUID）：`Assets/Samples/XR Interaction Toolkit/2.6.4/Starter Assets/`、`.../XR Device Simulator/`、`Assets/XRI/Settings/Resources/XRDeviceSimulatorSettings.asset`、`InteractionLayerSettings.asset`
- Modify: `ProjectSettings/ProjectSettings.asset`（`activeInputHandler: 2`）
- Modify: XR Plug-in Management 設定（Standalone 不勾任何 provider）
- Test: `Assets/Editor/Tests/XRSetupTests.cs`

**Interfaces:**
- Produces: prefab `Assets/Samples/XR Interaction Toolkit/2.6.4/Starter Assets/Prefabs/XR Origin (XR Rig).prefab` 供 Task 5 使用

- [ ] **Step 1: 寫失敗測試**

```csharp
[Test] public void Simulator_AutoInstantiate_InBuildsToo()
{
    var s = XRDeviceSimulatorSettings.Instance;
    Assert.IsTrue(s.automaticallyInstantiateSimulatorPrefab);
    Assert.IsFalse(s.automaticallyInstantiateInEditorOnly);
    Assert.IsNotNull(s.simulatorPrefab);
}
[Test] public void Standalone_HasNoXRLoader()   // XRGeneralSettingsPerBuildTarget 的 Standalone 設定：activeLoaders.Count == 0
[Test] public void InputHandling_IsBoth()        // ProjectSettings 文字含 "activeInputHandler: 2"
```

- [ ] **Step 2: 跑測試確認失敗**（套件還沒裝 → 編譯失敗也算）

- [ ] **Step 3: 改 manifest、複製 Samples 與 XRI 設定、改 `activeInputHandler`**；用 Unity 開一次讓套件安裝（Unity 會問是否重啟以啟用新的輸入系統，選 Yes），在 Project Settings 確認 PC 分頁沒勾 OpenXR，然後關掉 Unity。

- [ ] **Step 4: 跑測試確認全過，且 log 無編譯錯誤**（舊的 `PlayerWalker` 此時仍可用）

- [ ] **Step 5: Commit**

---

### Task 5: XRPlayer 取代 PlayerWalker

**Files:**
- Create: `Assets/Scripts/XRPlayer.cs`
- Modify: `Assets/Scripts/MarketLayout.cs`（加 `OriginCorrection`）
- Modify: `Assets/Scripts/MarketGame.cs:23,66,116,343,358-360`（型別改 `XRPlayer`；`MoveCamera` 改成傳送）
- Modify: `Assets/Scripts/Stall.cs`（prompt 文字的【E】改成【點擊】／Click）
- Modify: `Assets/Editor/MarketBuilder.cs:622-648`（`BuildPlayer`）、`BuildStall`（加 `XRSimpleInteractable`）
- Delete: `Assets/Scripts/PlayerWalker.cs`（功能全數搬到 `XRPlayer` 後才刪）
- Test: `Assets/Editor/Tests/LayoutTests.cs`

**Interfaces:**
- Consumes: Task 4 的 XR Origin prefab
- Produces（`XRPlayer : MonoBehaviour`，取代 `PlayerWalker` 的所有被引用成員）：
  - `Stall LookedAtStall { get; }`：右手射線 hover 中、距離 ≤ 4 m 的攤位
  - `bool AtExit { get; }`：`MarketLayout.IsAtExit(頭部位置)`
  - `Vector3 HeadPosition { get; }`、`Quaternion HeadRotation { get; }`
  - `Ray PointerRay { get; }`：右手射線的起點與方向
  - `bool TriggerDown { get; }`、`bool TriggerHeld { get; }`：右手 select 動作（Simulator 左鍵）
  - `void TeleportHeadTo(Vector3 pos, Quaternion rot)`：移動 XR Origin 讓頭部落在 pos、水平朝向 rot
  - `void ResetCamera()`：回到最近一次 `TeleportHeadTo` 前記下的位置
  - `void SetLocomotion(bool on)`：開關 Continuous Move／Turn provider；`OnEnable`/`OnDisable` 呼叫
- Produces: `static Vector3 MarketLayout.OriginCorrection(Vector3 headPos)` → `ClampToWalkable(headPos) - headPos`，y 恆為 0

- [ ] **Step 1: 寫失敗測試**

```csharp
[Test] public void OriginCorrection_InsideStreet_IsZero() => Assert.AreEqual(Vector3.zero, MarketLayout.OriginCorrection(new Vector3(MarketLayout.StreetAX, 1.6f, 10f)));
[Test] public void OriginCorrection_IntoLeftStalls_PushesRight()
{
    var d = MarketLayout.OriginCorrection(new Vector3(MarketLayout.StreetAX - MarketLayout.WalkHalfWidth - 1f, 1.6f, 10f));
    Assert.AreEqual(1f, d.x, 1e-4); Assert.AreEqual(0f, d.y); Assert.AreEqual(0f, d.z, 1e-4);
}
```

- [ ] **Step 2: 跑測試確認失敗；實作 `OriginCorrection`；跑測試確認通過**

- [ ] **Step 3: 實作 `XRPlayer`**

- `LateUpdate`：`origin.position += MarketLayout.OriginCorrection(head.position)`（處理 Simulator 平移和搖桿移動）
- 腳步聲沿用 `PlayerWalker` 的邏輯，改用頭部水平位移量累計
- hover 來源：每個 `Stall` 上的 `XRSimpleInteractable` 的 `hoverEntered`/`hoverExited`；`selectEntered` 且 `MarketGame.Instance.Phase == Walking` 時呼叫 `stall.Interact()`
- 右手 `XRRayInteractor.raycastTriggerInteraction = Collide`（攤位的 collider 是 trigger）
- 在出口時：左鍵打到空處也不會回家；回家改由 Task 6 的「回家結算」按鈕處理
- Continuous Move 速度 `1.4`、Snap Turn `45°`、關掉 Teleport interactor

- [ ] **Step 4: 改 `MarketGame`**：欄位型別 `XRPlayer`；`MoveCamera(...)` 兩處改成 `player.TeleportHeadTo(viewPoint...)` 與 `player.ResetCamera()`，回呼時序不變。

- [ ] **Step 5: 改 `MarketBuilder.BuildPlayer`**：實例化 XR Origin prefab 到原位置（y = 0、Tracking Origin Mode = Floor），加 `XRPlayer`；`BuildStall` 給每攤加 `XRSimpleInteractable`。刪除 `PlayerWalker.cs`。

- [ ] **Step 6: 全部測試通過＋重建無 error**

- [ ] **Step 7: 手動驗收（Unity Play，Simulator）**
  1. 右鍵按住移動滑鼠可轉頭，WASD 可走，眼睛高度約 1.6 m
  2. 一直往攤位走會被擋住，頭穿不進攤位
  3. 射線指到攤位時出現提示，左鍵打開商店
  4. 商店開著時 WASD 不會移動，關掉後恢復
  5. 撈金魚：視角移到遊戲位置，結束後回到原地

- [ ] **Step 8: Commit**

---

### Task 6: 場景內 UI（World Space）

**Files:**
- Create: `Assets/Scripts/PanelPlacement.cs`
- Modify: `Assets/Scripts/MarketUI.cs:56-60`（canvas 建立）、`:321-350`（`Update`、包包、提示）
- Modify: `Assets/Scripts/MarketGame.cs:75-93`（按鍵處理）
- Modify: `Assets/Editor/MarketBuilder.cs`（EventSystem 改用 `XRUIInputModule`）
- Test: `Assets/Editor/Tests/PanelPlacementTests.cs`、`Assets/Editor/Tests/KeyBindingTests.cs`

**Interfaces:**
- Consumes: `XRPlayer.HeadPosition/HeadRotation/AtExit/LookedAtStall`
- Produces: `static Pose PanelPlacement.InFront(Vector3 headPos, Vector3 headForward, float distance)`：forward 壓平到水平面再正規化（若接近零向量則用 `Vector3.forward`），位置 = `headPos + flatForward * distance`、y = `headPos.y - 0.1f`，rotation 讓面板正面朝向玩家
- Produces: `public const float MarketUI.PanelDistance = 1.4f`
- Produces: `static readonly KeyCode[] MarketGame.GameplayKeys`（遊戲用到的所有鍵）

- [ ] **Step 1: 寫失敗測試**

```csharp
[Test] public void InFront_LookingDown_StaysLevel()
{
    var p = PanelPlacement.InFront(new Vector3(0, 1.6f, 0), new Vector3(0, -0.9f, 0.1f).normalized, 1.4f);
    Assert.AreEqual(1.5f, p.position.y, 1e-4); Assert.AreEqual(1.4f, p.position.z, 1e-3);
}
[Test] public void InFront_StraightDown_FallsBackToForward()   // forward = Vector3.down → 位置 z = 1.4
[Test] public void NoGameplayKeyOverlapsSimulator()
{
    var simulator = new[] { KeyCode.Tab, KeyCode.Q, KeyCode.E, KeyCode.G, KeyCode.T, KeyCode.Y, KeyCode.Space, KeyCode.LeftShift, KeyCode.W, KeyCode.A, KeyCode.S, KeyCode.D };
    CollectionAssert.IsEmpty(MarketGame.GameplayKeys.Intersect(simulator));
}
```

- [ ] **Step 2: 跑測試確認失敗；實作 `PanelPlacement`；跑測試確認前兩個通過**

- [ ] **Step 3: 改 `MarketUI`**
  - 主 canvas：`RenderMode.WorldSpace`、`sizeDelta = 1920×1080`、`localScale = 0.0008`（寬約 1.5 m）；`GraphicRaycaster` 換成 `TrackedDeviceGraphicRaycaster`
  - 進入 Setup/Shopping/MiniGame 結果/Menu/Ended/Intro 等面板階段時，用 `PanelPlacement.InFront(..., PanelDistance)` 放一次（不跟頭）
  - HUD（錢包、飽足度、提示）：另一個小 world canvas，掛在相機下 `(0, -0.32, 1.0)`、`localScale = 0.0006`
  - 在出口時，HUD 提示換成「回家結算」按鈕（射線可點）
  - 包包：拿掉 `Tab`，改在選單面板（Menu）顯示包包內容
  - 預覽相機 `CopyFrom(Camera.main)` 保留
  - 套用 Global Constraints 的 Week 13 樣式：新增 `Assets/Scripts/UIStyle.cs`，提供 `static void Panel(Image img)`、`static void Button(Button b)`，所有面板與按鈕都經過它；`UISprite` 用 `AssetDatabase` 載不到時改由 builder 指定到 `MarketUI.panelSprite` 欄位
  - 預算設定（Setup）面板當作 Welcome 面板：加「怎麼玩」說明，第一條是「按 Tab 切換到手，才會出現射線」，接著是右鍵轉頭、WASD 走路、左鍵點攤位和按鈕

- [ ] **Step 4: 改 `MarketGame` 按鍵**：只保留 `Escape`（選單／離開商店）；`R` 重來改成只用結算面板的按鈕；定義 `GameplayKeys = { KeyCode.Escape }`。跑測試確認全過。

- [ ] **Step 5: 手動驗收**：預算設定、商店購買、簡介卡、選單、結算，每個按鈕都能用 Simulator 左鍵點到；低頭打開商店時面板仍在正前方；按 `Tab` 不會打開任何遊戲畫面。

- [ ] **Step 6: Commit**

---

### Task 7: 夜市導覽員 NPC（Week 13 對話系統）

**Files:**
- Modify: `Packages/manifest.json`（加 `"com.unity.textmeshpro": "3.0.7"`，同 `VR_Puzzle_Room`）
- Create: `Assets/Scripts/DialogueManager.cs`（從 `docs/teacher/DialogueManager_for_NPC.cs` 逐字複製）
- Create: `Assets/Editor/TmpSetup.cs`：`static void Run()` 匯入 `Packages/com.unity.textmeshpro/Package Resources/TMP Essential Resources.unitypackage`（`AssetDatabase.ImportPackage(path, false)`，已存在就跳過），並用 `TMP_FontAsset.CreateFontAsset(NotoSansTC-Bold.ttf)`（`AtlasPopulationMode.Dynamic`）建 `Assets/ThirdParty/Fonts/NotoSansTC-Bold SDF.asset`
- Create: `Assets/Scripts/GuideLines.cs`：`static DialogueLine[] All`
- Modify: `Assets/Editor/MixamoAnimatorBuilder.cs`（另產生 `Assets/Animations/Guide.controller`）
- Modify: `Assets/Editor/MarketBuilder.cs`（`BuildGuide()`）
- Test: `Assets/Editor/Tests/GuideTests.cs`

**Interfaces:**
- Consumes: `XRPlayer` 底下的 Main Camera（講義 3.11：Player 欄位填 `XR Origin → Camera Offset → Main Camera`）、Task 3 的 `Anim_Idle`、`Anim_Talking`、Task 6 的 `UIStyle`
- Produces: `Guide.controller`：Bool `IsTalking`；狀態 `Idle`（預設）、`Talking`；`Idle → Talking` 條件 `IsTalking == true`、`Talking → Idle` 條件 `IsTalking == false`，兩條都**不勾 Has Exit Time**（講義 3.9）
- Produces: `GuideLines.All`，speaker 一律「導覽員」，內容依序：
  1. 歡迎來到饒河街觀光夜市！
  2. 夜市中間一排攤位背對背，左邊是美食街，右邊是老街。
  3. 胡椒餅和雞排很熱門，要排隊喔。
  4. 按 Tab 切到手，用射線指著攤位，按左鍵就能逛。
  5. 錢花完，或走到出口，就可以回家結算。祝你逛得開心！

- [ ] **Step 1: 寫失敗測試**

```csharp
[Test] public void GuideController_HasIsTalkingAndNoExitTime()   // IsTalking 是 Bool；兩條 transition 的 hasExitTime == false；預設狀態名稱 Idle
[Test] public void GuideLines_NonEmpty_AndFitBox()                // 5 行、speaker 都是「導覽員」、每行 text.Length <= 30
[Test] public void ChineseFontAsset_Exists_AndDynamic()           // NotoSansTC-Bold SDF.asset 存在，atlasPopulationMode == Dynamic
[Test] public void DialogueManager_IsTeacherVersion()             // 讀檔內容含 "public float interactionDistance" 與 "npcAnimator.SetBool(\"IsTalking\""
```

- [ ] **Step 2: 跑測試確認失敗**

- [ ] **Step 3: 加 TextMeshPro 套件；實作 `TmpSetup.Run()`、`GuideLines`、`Guide.controller`；複製 `DialogueManager.cs`；跑測試確認通過**

- [ ] **Step 4: `MarketBuilder.BuildGuide()`**（照講義 2.2–2.8、3.5、3.11 的結構，用程式建）
  - NPC：挑一個 `Char_*.fbx`（實作時截圖給使用者選），放在入口廣場、玩家出生點右前方約 3 m，y = 0，面向出生點；Animator 用 `Guide.controller`
  - `DialogueCanvas`（World Space、`TrackedDeviceGraphicRaycaster`）放在 NPC 前方、高約 1.5 m，掛 `DialogueManager`
  - 子物件：`DialoguePanel`（`UIStyle.Panel`）→ `SpeakerTag`（360×80 天藍）→ `SpeakerText`（TMP 36 粗體黑字置中）、`DialogueText`（TMP 40 白字靠左）、`NextButton`（260×80，文字 TMP 36）；`TalkButton`（420×60，文字「跟導覽員聊聊」，放在 `DialogueCanvas` 底下、panel 上方，不在 panel 裡）
  - 所有 TMP 文字用 `NotoSansTC-Bold SDF`
  - 欄位：`lines = GuideLines.All`、`typingSpeed = 0.03`、`player = Main Camera`、`npc = NPC transform`、`npcAnimator = NPC Animator`、**`interactionDistance = 3`**（講義 3.11 寫 3；程式預設 2 會太近：距離是用頭部高度 1.6 m 和 NPC 腳底算的，設 2 的話水平要貼到 1.2 m 內才會出現按鈕）
  - 按鈕事件用 `UnityEventTools.AddPersistentListener`：`NextButton → DialogueManager.Next`、`TalkButton → DialogueManager.StartDialogue`

- [ ] **Step 5: 重建無 error；手動驗收（照講義 Week 13 檢查清單）**
  1. 開場導覽員在待機，沒有對話框、沒有按鈕
  2. 走到 3 m 內出現「跟導覽員聊聊」，射線指到按鈕變天藍
  3. 點下去 NPC 播 Talking，中文逐字打出、沒有方框
  4. Next 逐行前進，最後一行顯示 Close，關掉後 NPC 回到 Idle
  5. 對話中走遠，對話框自動關閉

- [ ] **Step 6: Commit**

---

### Task 8: 小遊戲改用 XR 射線

**Files:**
- Modify: `Assets/Scripts/MiniGame.cs`（`MouseRay`、`HandleMouse`）
- Modify: `Assets/Scripts/PachinkoGame.cs`（兩處 `Input.` 呼叫）
- 其餘 `*Game.cs` 只用 `HandleMouse`/`Click(Ray)`，不需改

**Interfaces:**
- Consumes: `XRPlayer.PointerRay`、`TriggerDown`、`TriggerHeld`
- Produces: `MiniGame.PointerRay`（取代 `MouseRay`）；`HandleMouse` 改名 `HandlePointer`

- [ ] **Step 1**：`MiniGame.PointerRay => MarketGame.Instance.player.PointerRay`；`HandlePointer` 在 `running && player.TriggerDown` 時呼叫 `OnClick(PointerRay)`。Pachinko 中「按住」改用 `TriggerHeld`。用 IDE 全域改名 `HandleMouse` → `HandlePointer`。
- [ ] **Step 2: 編譯無錯、全部測試通過**
- [ ] **Step 3: 手動驗收**：射氣球、套圈圈、撈金魚、夾娃娃機、棒球九宮格、彈珠台 6 個都能用左鍵玩完並拿到結果。
- [ ] **Step 4: Commit**

抓取（Grip 拿圈圈、網子）**不在本計畫**；6 個遊戲都能用射線玩之後，若還有時間再另開計畫。

---

### Task 9: 熱門攤位排隊

**Files:**
- Create: `Assets/Scripts/StallQueue.cs`（純 C# 類別）
- Create: `Assets/Scripts/StallQueueSpot.cs`（MonoBehaviour，掛在熱門攤位）
- Modify: `Assets/Scripts/MarketData.cs`（`StallInfo.hot`、`HotStalls`）
- Modify: `Assets/Scripts/CrowdWalker.cs`（加入／排隊／離開）
- Modify: `Assets/Scripts/MarketGame.cs`（玩家點餐等待時間）
- Modify: `Assets/Scripts/MarketUI.cs`（顯示「前面還有 N 位客人」）
- Modify: `Assets/Editor/MarketBuilder.cs`（熱門攤位加 `StallQueueSpot`）
- Test: `Assets/Editor/Tests/StallQueueTests.cs`

**Interfaces:**
- Produces（`StallQueue`）：`const float SecondsPerCustomer = 2.5f`；`StallQueue(int capacity)`；`int Count`；`bool TryJoin(int id)`；`void Leave(int id)`；`int PositionOf(int id)`（不在隊伍回傳 -1）；`float ExtraWait => Count * SecondsPerCustomer`；`int? Tick(float dt)`：累計時間，滿 `SecondsPerCustomer` 就讓第一位離開並回傳其 id
- Produces（`StallQueueSpot`）：`StallQueue Queue`；`Vector3 SlotPosition(int i)`：櫃台前方往街道 0.9 m、沿街道方向每格間隔 0.7 m；開場預先放 2–3 個 NPC
- Produces：`MarketData.HotStalls = { "豪大雞排", "胡椒餅", "珍珠奶茶", "蚵仔煎" }`；`StallInfo.hot`
- Consumes：`Mixamo.controller` 的 `Walking`

- [ ] **Step 1: 寫失敗測試**

```csharp
[Test] public void TryJoin_BeyondCapacity_False()   { var q = new StallQueue(2); Assert.IsTrue(q.TryJoin(1)); Assert.IsTrue(q.TryJoin(2)); Assert.IsFalse(q.TryJoin(3)); }
[Test] public void TryJoin_SameIdTwice_False()
[Test] public void Leave_ShiftsPositions()           { /* 1,2,3 → Leave(1) → PositionOf(2)==0, PositionOf(3)==1, PositionOf(1)==-1 */ }
[Test] public void Tick_ReleasesFrontAfterInterval() { /* Tick(2.4f)==null; Tick(0.2f)==1; Count 減 1 */ }
[Test] public void ExtraWait_IsCountTimesSeconds()   { /* 3 人 → 7.5f */ }
[Test] public void HotStalls_ExactlyFour_AndAllExist()
```

- [ ] **Step 2: 跑測試確認失敗；實作 `StallQueue`、`HotStalls`；跑測試確認通過**

- [ ] **Step 3: 實作 `StallQueueSpot` 與 `CrowdWalker` 行為**：路人經過熱門攤位 2 m 內、隊伍未滿時 40% 機率加入 → 走到 `SlotPosition(PositionOf(id))` → `Walking=false` 站著（`LookAround`）→ 前面的人離開就往前一格 → 輪到自己後 `Tick` 釋放 → 回到原路線。NPC 被 `Respawn` 銷毀前一定要 `Leave`。
- [ ] **Step 4: 玩家點餐**：熱門攤位的製作時間 = 原 `prepTime + Queue.ExtraWait`，等待時提示文字顯示前面人數。
- [ ] **Step 5: 手動驗收**：4 個熱門攤位前都看得到排隊；隊伍會前進、不會穿模疊在同一格；玩 3 分鐘後沒有 NPC 卡在原地。
- [ ] **Step 6: Commit**

---

### Task 10: 老闆叫賣字幕泡泡

**Files:**
- Create: `Assets/Scripts/BarkerLines.cs`（靜態資料）
- Create: `Assets/Scripts/Barker.cs`（MonoBehaviour，掛在每個非設施攤位的老闆）
- Modify: `Assets/Editor/MarketBuilder.cs`（`Character()` 建老闆時加 `Barker`）
- Test: `Assets/Editor/Tests/BarkerTests.cs`

**Interfaces:**
- Produces：`static string[] BarkerLines.For(StallInfo info)`：熱門／代表性攤位用專屬台詞（例：豪大雞排「雞排剛起鍋，趁熱吃喔！」、胡椒餅「胡椒餅剛出爐，小心燙！」），其他依 `StallKind` 用通用台詞並代入攤名或第一個商品名；Facility 回傳空陣列
- Produces：`static bool Barker.ShouldBark(float distance, float sinceLast, float cooldown, int activeCount)`：`distance <= 5f && sinceLast >= cooldown && activeCount < 2`
- Consumes：`XRPlayer.HeadPosition`、`Mixamo.controller` 的 `Greet`、字型 `Assets/ThirdParty/Fonts/NotoSansTC-Bold.ttf`

- [ ] **Step 1: 寫失敗測試**

```csharp
[Test] public void EveryNonFacilityStall_HasLines()   // Rows 中所有 kind != Facility 的攤位 For(s).Length >= 1
[Test] public void Facility_HasNoLines()
[Test] public void Lines_HaveNoUnfilledPlaceholders() // 所有台詞不含 "{" 或 "}"
[Test] public void ShouldBark_Rules()                 // (4,10,8,0)=true；(6,10,8,0)=false；(4,5,8,0)=false；(4,10,8,2)=false
```

- [ ] **Step 2: 跑測試確認失敗；實作 `BarkerLines`、`ShouldBark`；跑測試確認通過**

- [ ] **Step 3: 實作 `Barker`**：`Phase == Walking` 時每幀檢查 `ShouldBark`；觸發時隨機選一句，在老闆頭上 2.1 m 顯示 world-space 泡泡 3 秒（白底黑字、永遠面向玩家），同時 `SetTrigger("Greet")`；cooldown 每次隨機 8–14 秒；用靜態計數限制同時最多 2 個泡泡。

- [ ] **Step 4: 手動驗收**：沿美食街走一趟，隔幾秒會有老闆冒泡並揮手；字不會被裁切，不會同時出現超過 2 個泡泡。
- [ ] **Step 5: Commit**

---

### Task 11: 饒河夜市藍本、輸出與文件

**Files:**
- Modify: `Assets/Editor/MarketBuilder.cs`（入口牌樓文字 `BuildGate(...)`；`BuildMac` 的 `productName`）
- Modify: `README.md`（操作說明改 XR、加「真實性依據」章節）
- Modify: `PROGRESS.md`

- [ ] **Step 1: 入口牌樓**：主標「饒河街觀光夜市」、副標「Raohe St. Night Market（參考設計）」。
- [ ] **Step 2: README「真實性依據」**：逐條寫出對應關係並附來源連結（實作時查證、找不到來源的就不寫）：中央攤位背對背、兩側單向人流（對應 `MarketLayout` 三排兩街）；入口旁的松山慈祐宮（對應廟口）；胡椒餅排隊（對應 Task 9 熱門攤位）。
- [ ] **Step 3: README 操作表改成 Simulator 操作**：按住右鍵轉頭、WASD 走路、左鍵點攤位和按鈕、Esc 選單。
- [ ] **Step 4: 輸出 Mac 版**

Run: `BUILD_OUT=Builds/NightMarket.app $UNITY -batchmode -quit -projectPath $PROJ -executeMethod MarketBuilder.BuildMac -logFile -`
Expected: log 有 `[Market] Build result: Succeeded`；打開 `Builds/NightMarket.app`，左下角有 XR Device Simulator 面板，能完成「設定預算 → 逛 → 買雞排排隊 → 玩撈金魚 → 回家結算」一整輪。

- [ ] **Step 5: PROGRESS.md 最終更新**：測試數、程式碼行數（`cat Assets/Scripts/*.cs Assets/Editor/*.cs | wc -l`）、已完成、未完成（Windows 輸出、抓取式小遊戲）、已知限制（Mixamo 人物多為歐美長相、FPS 實測值）。
- [ ] **Step 6: Commit，開 PR 合併到 main**

Windows `.exe` 不在本計畫：確定展示電腦後，照老師 PDF 第 1–2 節，在 Unity Hub 加裝 Windows Build Support (Mono) 再輸出。
