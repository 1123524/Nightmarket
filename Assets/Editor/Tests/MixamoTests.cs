using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public class MixamoTests
{
    const string CharDir = "Assets/ThirdParty/Mixamo/Characters";
    const string AnimDir = "Assets/ThirdParty/Mixamo/Animations";
    static readonly string[] Chars = { "Ch02", "Ch06", "Ch08", "Ch38", "Peasant" };

    static AnimationClip Clip(string name) =>
        AssetDatabase.LoadAllAssetsAtPath($"{AnimDir}/Anim_{name}.fbx").OfType<AnimationClip>().First(c => !c.name.StartsWith("__preview__"));

    [Test] public void Characters_AreHumanoidWithValidAvatar()
    {
        foreach (var c in Chars)
        {
            string path = $"{CharDir}/Char_{c}.fbx";
            var imp = (ModelImporter)AssetImporter.GetAtPath(path);
            Assert.IsNotNull(imp, path);
            Assert.AreEqual(ModelImporterAnimationType.Human, imp.animationType, path);
            var avatar = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Avatar>().FirstOrDefault();
            Assert.IsTrue(avatar != null && avatar.isValid && avatar.isHuman, path);
        }
    }

    [Test] public void Characters_TexturesExtracted()
    {
        string dir = CharDir + "/Textures";
        Assert.IsTrue(Directory.Exists(dir));
        int n = Directory.GetFiles(dir).Count(f => f.EndsWith(".png") || f.EndsWith(".jpg") || f.EndsWith(".jpeg") || f.EndsWith(".tga"));
        Assert.GreaterOrEqual(n, 5);
    }

    [Test] public void LoopingClips_LoopTimeOn()
    {
        foreach (var n in new[] { "Walking", "Idle", "LookAround", "SadIdle", "Sitting", "Talking" })
            Assert.IsTrue(Clip(n).isLooping, n);
    }

    [Test] public void OneShotClips_LoopTimeOff()
    {
        foreach (var n in new[] { "Greeting", "HeadNod" })
            Assert.IsFalse(Clip(n).isLooping, n);
    }

    [Test] public void Controller_HasParameters()
    {
        var ctrl = AssetDatabase.LoadAssetAtPath<AnimatorController>("Assets/Animations/Mixamo.controller");
        Assert.IsNotNull(ctrl);
        var p = ctrl.parameters.ToDictionary(x => x.name, x => x.type);
        Assert.AreEqual(AnimatorControllerParameterType.Bool, p["Walking"]);
        Assert.AreEqual(AnimatorControllerParameterType.Trigger, p["Happy"]);
        Assert.AreEqual(AnimatorControllerParameterType.Trigger, p["Greet"]);
    }
}
