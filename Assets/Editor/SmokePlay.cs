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
            case 60: Shot("1_setup"); break;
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
            case 610:
                File.WriteAllText(Path.Combine(dir, "errors.txt"), string.Join("\n\n", errors));
                Debug.Log($"[Smoke] done, errors={errors.Count}");
                EditorApplication.update -= Tick;
                SessionState.SetBool(Key, false);
                EditorApplication.Exit(errors.Count == 0 ? 0 : 3);
                break;
        }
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
