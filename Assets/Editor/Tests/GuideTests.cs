using System.IO;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public class GuideTests
{
    [Test] public void GuideController_HasIsTalkingAndNoExitTime()
    {
        var ctrl = AssetDatabase.LoadAssetAtPath<AnimatorController>(MixamoAnimatorBuilder.GuideControllerPath);
        Assert.IsNotNull(ctrl);
        Assert.AreEqual(AnimatorControllerParameterType.Bool, ctrl.parameters.Single(p => p.name == "IsTalking").type);
        var sm = ctrl.layers[0].stateMachine;
        Assert.AreEqual("Idle", sm.defaultState.name);
        var states = sm.states.Select(s => s.state).ToList();
        var trans = states.SelectMany(s => s.transitions).ToList();
        Assert.AreEqual(2, trans.Count);
        Assert.IsTrue(trans.All(t => !t.hasExitTime));
    }

    [Test] public void GuideLines_NonEmpty_AndFitBox()
    {
        Assert.AreEqual(5, GuideLines.All.Length);
        foreach (var l in GuideLines.All)
        {
            Assert.AreEqual("導覽員", l.speaker);
            Assert.That(l.text.Length, Is.InRange(1, 30), l.text);
        }
    }

    [Test] public void ChineseFontAsset_Exists_AndDynamic()
    {
        var f = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(TmpSetup.FontAssetPath);
        Assert.IsNotNull(f);
        Assert.AreEqual(AtlasPopulationMode.Dynamic, f.atlasPopulationMode);
    }

    [Test] public void DialogueManager_IsTeacherVersion()
    {
        string mine = File.ReadAllText("Assets/Scripts/DialogueManager.cs");
        string teacher = File.ReadAllText("docs/teacher/DialogueManager_for_NPC.cs");
        Assert.AreEqual(teacher, mine);
    }
}
