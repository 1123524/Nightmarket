using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// 開發用：batchmode 進 Play mode 跑一輪，截圖並記錄例外。
// 用法：Unity -batchmode -projectPath ... -executeMethod SmokePlay.Run   （SMOKE_DIR 指定截圖資料夾）
[InitializeOnLoad]
public static class SmokePlay
{
    const string Key = "SmokePlay.Active";

    // 進 Play mode 會重新載入程式，靜態變數會清掉，所以用 SessionState 記住要繼續跑
    static SmokePlay()
    {
        if (!SessionState.GetBool(Key, false)) return;
        dir = SessionState.GetString(Key + ".dir", "Smoke");
        Application.logMessageReceived += OnLog;
        EditorApplication.update += Tick;
    }

    static void OnLog(string msg, string stack, LogType type)
    {
        if (type == LogType.Exception || type == LogType.Error) errors.Add(type + ": " + msg + "\n" + stack);
    }

    static int frame;
    static readonly List<string> errors = new List<string>();
    static string dir;
    static Vector3 headBefore;
    static float soakStart = -1f, lastSnap;
    static int maxBubbles; static bool barkShot, walkStarted;
    static System.Collections.Generic.Dictionary<CrowdWalker, Vector3> snap;

    public static void Run()
    {
        dir = System.Environment.GetEnvironmentVariable("SMOKE_DIR") ?? "Smoke";
        Directory.CreateDirectory(dir);
        EditorSceneManager.OpenScene(MarketBuilder.ScenePath);
        SessionState.SetBool(Key, true);
        SessionState.SetString(Key + ".dir", dir);
        EditorApplication.EnterPlaymode();
    }

    static void Tick()
    {
        if (!EditorApplication.isPlaying) return;
        frame++;
        var game = MarketGame.Instance;
        switch (frame)
        {
            case 60:
                Shot("1_setup");
                Debug.Log($"[Smoke] setup locked={game.player.Locked} headY={game.player.HeadPosition.y:0.00}");
                if (!game.player.Locked) errors.Add("player can move during Setup");
                break;
            case 70: game.BeginWalking(); break;
            case 120: Shot("2_walking"); break;
            case 130:
                var stall = Object.FindObjectOfType<Stall>();
                foreach (var s in Object.FindObjectsOfType<Stall>())
                    if (s.Info.name == "豪大雞排") stall = s;
                game.OpenStall(stall);
                break;
            case 180: Shot("3_shop"); break;
            case 190: game.CloseStall(); break;
            case 200: game.GetType().GetMethod("SetPhase", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(game, new object[] { MarketPhase.Menu }); break;
            case 250: Shot("4_menu"); break;
            case 255: game.ResumeWalking(); break;
            case 260:   // 走到導覽員旁邊、按 Talk
                var origin = game.player.GetComponent<Unity.XR.CoreUtils.XROrigin>();
                var npc = GameObject.Find("NPC").transform;
                origin.MoveCameraToWorldLocation(npc.position + npc.forward * 2f + Vector3.up * 1.6f);
                origin.RotateAroundCameraUsingOriginUp(Mathf.DeltaAngle(game.player.Camera.transform.eulerAngles.y, Quaternion.LookRotation(-npc.forward).eulerAngles.y + 20f));
                break;
            case 300: Shot("5_guide_near"); break;
            case 305: Object.FindObjectOfType<DialogueManager>().StartDialogue(); break;
            case 330: Shot("6_guide_typing"); break;
            case 400: Shot("7_guide_line"); Debug.Log("[Smoke] talking=" + GameObject.Find("NPC").GetComponent<Animator>().GetBool("IsTalking")); break;
            case 410:   // 小遊戲：射氣球
                Object.FindObjectOfType<DialogueManager>().CloseDialogue();
                headBefore = game.player.HeadPosition;
                foreach (var s in Object.FindObjectsOfType<Stall>())
                    if (s.Info.name == "射氣球") game.OpenStall(s);
                game.StartMiniGame(game.CurrentStall.miniGame);
                break;
            case 450: Shot("8_minigame"); break;
            case 460: case 470: case 480: case 490: case 500:
                if (game.CurrentGame != null) game.CurrentGame.Click(new Ray(game.player.Camera.transform.position, game.player.Camera.transform.forward));
                break;
            case 560: Shot("9_minigame_after"); Debug.Log("[Smoke] game status=" + (game.CurrentGame != null ? game.CurrentGame.Status : "ended")); break;
            case 570: if (game.CurrentGame != null) game.CurrentGame.GetType().GetMethod("Finish", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(game.CurrentGame, new object[] { "安慰獎", "smoke" }); break;
            case 580: game.LeaveMiniGame(); break;
            case 600:
                Debug.Log($"[Smoke] back distance={(game.player.HeadPosition - headBefore).magnitude:0.00} phase={game.Phase}");
                Shot("10_back");
                break;
            case 610:   // 站到街上看隊伍（逛街狀態才能移動）
                var o = game.player.GetComponent<Unity.XR.CoreUtils.XROrigin>();
                var hot = Object.FindObjectsOfType<StallQueueSpot>()[0];
                Vector3 eye = hot.SlotPosition(2) + hot.transform.forward * 3.5f + Vector3.up * 1.6f;
                o.MoveCameraToWorldLocation(eye);
                o.RotateAroundCameraUsingOriginUp(Mathf.DeltaAngle(game.player.Camera.transform.eulerAngles.y, Quaternion.LookRotation(hot.SlotPosition(2) - eye).eulerAngles.y));
                Debug.Log("[Smoke] queue view at " + hot.name);
                break;
            case 660: Shot("11_queue_view"); break;
            case 670:   // 排隊：在豪大雞排點炸雞排
                foreach (var s in Object.FindObjectsOfType<Stall>())
                    if (s.Info.name == "豪大雞排") game.OpenStall(s);
                Debug.Log("[Smoke] queue at start=" + game.CurrentStall.GetComponent<StallQueueSpot>().Queue.Count);
                game.TryBuy(game.CurrentStall.Info.items[0]);
                Debug.Log($"[Smoke] prepTotal={game.PrepTotal:0.0} queueWait={game.QueueWait:0.0} ahead={game.QueueAhead}");
                break;
            case 700:
                Shot("12_queue_wait");
                Time.timeScale = 4f;
                soakStart = Time.time;
                snap = Positions(); lastSnap = Time.time;
                break;
        }
        TrackPops();
        if (soakStart >= 0f) WalkFoodStreet(Time.time - soakStart);
        if (soakStart >= 0f && Time.time - soakStart > 180f) Finish();
        else if (soakStart >= 0f && Time.time - lastSnap >= 60f) StuckCheck();
    }

    // 影片裡的問題：人物在玩家眼前憑空出現／消失。每一幀記下所有路人和排隊客人，
    // 新出現或剛消失的那個位置如果在鏡頭看得到的範圍內，就算一次「眼前出現／消失」
    static System.Collections.Generic.Dictionary<int, Vector3> people = new System.Collections.Generic.Dictionary<int, Vector3>();
    static int popsInView, popsTotal;
    // 走路動畫的身體有沒有「往前滑一步再跳回來」：量臀部相對人物位置的前後偏移範圍
    static CrowdWalker sampled; static float hipMin = 99f, hipMax = -99f, hipYMin = 99f, hipYMax = -99f, sampledTime;
    static void SampleHips()
    {
        bool Visible(CrowdWalker w) => !w.Waiting && System.Linq.Enumerable.Any(w.GetComponentsInChildren<Renderer>(), r => r.isVisible);
        if (sampled == null || !Visible(sampled))
        {
            foreach (var w in Object.FindObjectsOfType<CrowdWalker>()) if (Visible(w)) { sampled = w; break; }
            if (sampled == null || !Visible(sampled)) return;
        }
        var hips = sampled.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Hips);
        var local = sampled.transform.InverseTransformPoint(hips.position) * sampled.transform.lossyScale.z;
        hipMin = Mathf.Min(hipMin, local.z); hipMax = Mathf.Max(hipMax, local.z);
        hipYMin = Mathf.Min(hipYMin, local.y); hipYMax = Mathf.Max(hipYMax, local.y);
        sampledTime += Time.unscaledDeltaTime;
    }

    // 每秒記一次熱門攤位隊伍人數（只算真的排在隊伍裡的）
    static int[] queueHist = new int[8]; static float nextQueueSample;
    static void SampleQueues()
    {
        if (soakStart < 0f || Time.time < nextQueueSample) return;
        nextQueueSample = Time.time + 1f;
        foreach (var sp in Object.FindObjectsOfType<StallQueueSpot>()) queueHist[Mathf.Min(sp.Queue.Count, 7)]++;
        CountOverlaps();
    }

    // 人物互相穿過：每秒檢查所有路人和排隊客人兩兩的水平距離，小於 0.4 m 算一次
    static int overlapPairs, overlapSamples;
    static System.Collections.Generic.Dictionary<string, int> overlapKinds = new System.Collections.Generic.Dictionary<string, int>();
    static string Kind(Component c)
    {
        if (c is CrowdWalker w) return w.Waiting ? "waitEnd" : "walker";
        var q = (QueueCustomer)c;
        return q.State;
    }
    static void CountOverlaps()
    {
        var ps = new System.Collections.Generic.List<Component>();
        ps.AddRange(Object.FindObjectsOfType<CrowdWalker>());
        ps.AddRange(Object.FindObjectsOfType<QueueCustomer>());
        for (int i = 0; i < ps.Count; i++)
            for (int j = i + 1; j < ps.Count; j++)
            {
                var d = ps[i].transform.position - ps[j].transform.position; d.y = 0f;
                if (d.magnitude >= 0.4f) continue;
                overlapPairs++;
                var a = new[] { Kind(ps[i]), Kind(ps[j]) }; System.Array.Sort(a);
                string k = a[0] + "+" + a[1];
                overlapKinds[k] = overlapKinds.TryGetValue(k, out int v) ? v + 1 : 1;
            }
        overlapSamples++;
    }

    static void TrackPops()
    {
        SampleHips();
        SampleQueues();
        var now = new System.Collections.Generic.Dictionary<int, Vector3>();
        // 用人物本身（GameObject）當 key：路人轉去排隊時是同一個人換了腳本，不算出現／消失
        foreach (var w in Object.FindObjectsOfType<CrowdWalker>()) now[w.gameObject.GetInstanceID()] = w.transform.position;
        foreach (var c in Object.FindObjectsOfType<QueueCustomer>()) now[c.gameObject.GetInstanceID()] = c.transform.position;
        if (people.Count > 0)
        {
            foreach (var kv in now) if (!people.ContainsKey(kv.Key)) Pop(kv.Value, "appear");
            foreach (var kv in people) if (!now.ContainsKey(kv.Key)) Pop(kv.Value, "vanish");
        }
        people = now;
        lastTrackFrame = Time.frameCount;
    }
    static int lastTrackFrame;
    static void Pop(Vector3 p, string what)
    {
        popsTotal++;
        if (MarketCrowd.Hidden(p)) return;
        // 剛好在 40 m 隱藏距離邊緣：上一幀 39.9 m、消失那幀超過 40 m，遠到看不出來，不算
        var cvp = Camera.main.WorldToViewportPoint(p + Vector3.up * 1.2f);
        if (cvp.z > MarketCrowd.HideDistance - 1f) return;
        popsInView++;
        var vp = Camera.main.WorldToViewportPoint(p + Vector3.up * 1.2f);
        Debug.Log($"[Smoke] POP IN VIEW: {what} at {p} vp={vp} framesSinceLastTrack={Time.frameCount - lastTrackFrame} cam={Camera.main.transform.position}");
    }

    static System.Collections.Generic.Dictionary<CrowdWalker, Vector3> Positions()
    {
        var d = new System.Collections.Generic.Dictionary<CrowdWalker, Vector3>();
        foreach (var w in Object.FindObjectsOfType<CrowdWalker>()) d[w] = w.transform.position;
        return d;
    }

    // 60 秒內完全沒動的路人 = 卡住
    static void StuckCheck()
    {
        int stuck = 0;
        foreach (var kv in snap)
            if (kv.Key != null && !kv.Key.Waiting && (kv.Key.transform.position - kv.Value).magnitude < 0.2f) stuck++;
        Debug.Log($"[Smoke] t={Time.time - soakStart:0} approaching=" + string.Join(",", System.Linq.Enumerable.Select(Object.FindObjectsOfType<StallQueueSpot>(), s => s.Approaching)) + $" recruited={MarketCrowd.Recruited} fromGate={MarketCrowd.SentFromGate} noCandidate={MarketCrowd.NoCandidate} stuck={stuck} customers={Object.FindObjectsOfType<QueueCustomer>().Length} queues=" + string.Join(",", System.Linq.Enumerable.Select(Object.FindObjectsOfType<StallQueueSpot>(), s => s.Queue.Count)));
        if (stuck > 0) errors.Add($"{stuck} crowd walkers stuck");
        snap = Positions(); lastSnap = Time.time;
    }

    // 做好炸雞排後沿美食街走，看老闆叫賣泡泡
    static void WalkFoodStreet(float t)
    {
        var game = MarketGame.Instance;
        if (t < 20f) return;
        if (!walkStarted)
        {
            if (game.IsPreparing) return;
            game.CloseStall();
            walkStarted = true;
            return;
        }
        if (game.Phase != MarketPhase.Walking) return;
        float z = MarketLayout.FirstStallZ + Mathf.PingPong((t - 20f) * 1.4f, MarketLayout.LastStallZ - MarketLayout.FirstStallZ);
        var o = game.player.GetComponent<Unity.XR.CoreUtils.XROrigin>();
        o.MoveCameraToWorldLocation(new Vector3(MarketLayout.StreetAX + 0.8f, 1.6f, z));
        maxBubbles = Mathf.Max(maxBubbles, Barker.Active);
        if (!barkShot && Barker.Active > 0 && t > 25f)
        {
            Barker b = null;
            foreach (var x in Object.FindObjectsOfType<Barker>()) if (x.Showing) b = x;
            Vector3 look = b.BubblePosition - game.player.Camera.transform.position;
            o.RotateAroundCameraUsingOriginUp(Mathf.DeltaAngle(game.player.Camera.transform.eulerAngles.y, Quaternion.LookRotation(look).eulerAngles.y));
            Debug.Log($"[Smoke] barker {b.transform.parent.name} bubble={b.BubblePosition} dist={look.magnitude:0.0}");
            barkShot = true;
            EditorApplication.delayCall += () => Shot("13_barker");
        }
    }

    static void Finish()
    {
        Debug.Log($"[Smoke] maxBubbles={maxBubbles} barkShot={barkShot}");
        if (maxBubbles > Barker.MaxActive) errors.Add("too many bark bubbles: " + maxBubbles);
        // 選單和 HUD 的每個元件都要畫在場景物件上面（不然會被攤位道具擋住）
        int notOverlay = 0, uiTotal = 0;
        foreach (var g in Resources.FindObjectsOfTypeAll<UnityEngine.UI.Graphic>())
        {
            var c = g.canvas; if (c == null || c.rootCanvas.name != "UI Canvas" && c.rootCanvas.name != "HUD Canvas") continue;
            uiTotal++;
            if (g.material != UIOverlay.Material) { notOverlay++; if (notOverlay <= 3) Debug.Log($"[Smoke] UI not overlay: {g.name} under {g.transform.parent?.name}"); }
        }
        Debug.Log($"[Smoke] UI graphics={uiTotal} notOverlay={notOverlay}");
        if (notOverlay > 0) errors.Add($"{notOverlay} UI graphics can be hidden by world objects");
        Debug.Log($"[Smoke] people appear/vanish total={popsTotal} inView={popsInView}");
        Debug.Log($"[Smoke] overlapping pairs (<0.4 m) total={overlapPairs} over {overlapSamples} samples: " + string.Join(", ", System.Linq.Enumerable.Select(overlapKinds, kv => kv.Key + "=" + kv.Value)));
        int n = System.Linq.Enumerable.Sum(queueHist);
        Debug.Log("[Smoke] queue length share (0..7): " + string.Join(" ", System.Linq.Enumerable.Select(queueHist, h => $"{100f * h / Mathf.Max(1, n):0}%")) + $" samples={n}");
        Debug.Log($"[Smoke] walker hips forward range={hipMax - hipMin:0.00} m, up-down range={hipYMax - hipYMin:0.00} m, sampled {sampledTime:0}s");
        if (hipMax - hipMin > 0.4f) errors.Add($"walk animation drifts {hipMax - hipMin:0.00} m and snaps back");
        if (popsInView > 0) errors.Add($"{popsInView} people appeared/vanished in view");
        soakStart = -1f;
        Time.timeScale = 1f;
        File.WriteAllText(Path.Combine(dir, "errors.txt"), string.Join("\n\n", errors));
        Debug.Log($"[Smoke] done, errors={errors.Count}");
        EditorApplication.update -= Tick;
        SessionState.SetBool(Key, false);
        EditorApplication.Exit(errors.Count == 0 ? 0 : 3);
    }

    static void Shot(string name)
    {
        var cam = MarketGame.Instance.player.Camera;
        var rt = new RenderTexture(1600, 900, 24);
        var prevTarget = cam.targetTexture;
        var eye = cam.stereoTargetEye;
        cam.stereoTargetEye = StereoTargetEyeMask.None;
        cam.targetTexture = rt;
        cam.Render();
        RenderTexture.active = rt;
        var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
        File.WriteAllBytes(Path.Combine(dir, name + ".png"), tex.EncodeToPNG());
        RenderTexture.active = null;
        cam.targetTexture = prevTarget;
        cam.stereoTargetEye = eye;
    }
}
