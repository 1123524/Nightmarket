using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// 產生人物用的 Animator：Idle / Walk，Happy → 點頭、Greet → 招呼
public static class MixamoAnimatorBuilder
{
    public const string ControllerPath = "Assets/Animations/Mixamo.controller";

    public static AnimationClip Clip(string name) =>
        AssetDatabase.LoadAllAssetsAtPath($"{MixamoImport.AnimDir}/Anim_{name}.fbx")
            .OfType<AnimationClip>().First(c => !c.name.StartsWith("__preview__"));

    [MenuItem("Night Market/Build Mixamo Animator")]
    public static void Build()
    {
        AssetDatabase.DeleteAsset(ControllerPath);
        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
        ctrl.AddParameter("Walking", AnimatorControllerParameterType.Bool);
        ctrl.AddParameter("Happy", AnimatorControllerParameterType.Trigger);
        ctrl.AddParameter("Greet", AnimatorControllerParameterType.Trigger);

        var sm = ctrl.layers[0].stateMachine;
        var idle = sm.AddState("Idle"); idle.motion = Clip("Idle");
        var walk = sm.AddState("Walk"); walk.motion = Clip("Walking");
        var nod = sm.AddState("Nod"); nod.motion = Clip("HeadNod");
        var greet = sm.AddState("Greeting"); greet.motion = Clip("Greeting");
        sm.defaultState = idle;

        Instant(idle, walk).AddCondition(AnimatorConditionMode.If, 0, "Walking");
        Instant(walk, idle).AddCondition(AnimatorConditionMode.IfNot, 0, "Walking");
        Instant(idle, nod).AddCondition(AnimatorConditionMode.If, 0, "Happy");
        Instant(idle, greet).AddCondition(AnimatorConditionMode.If, 0, "Greet");
        Back(nod, idle);
        Back(greet, idle);
        AssetDatabase.SaveAssets();
    }

    static AnimatorStateTransition Instant(AnimatorState from, AnimatorState to)
    {
        var t = from.AddTransition(to);
        t.hasExitTime = false;
        t.duration = 0.2f;
        return t;
    }

    static void Back(AnimatorState from, AnimatorState to)
    {
        var t = from.AddTransition(to);
        t.hasExitTime = true;
        t.exitTime = 0.95f;
        t.duration = 0.2f;
    }
}
