using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.XR.Management;

public class XRSetupTests
{
    [Test] public void Simulator_AutoInstantiate_InBuildsToo()
    {
        // XRDeviceSimulatorSettings 在 XRI 2.6.4 是 internal，改讀序列化欄位
        var asset = AssetDatabase.LoadMainAssetAtPath("Assets/XRI/Settings/Resources/XRDeviceSimulatorSettings.asset");
        Assert.IsNotNull(asset);
        var so = new SerializedObject(asset);
        Assert.IsTrue(so.FindProperty("m_AutomaticallyInstantiateSimulatorPrefab").boolValue);
        Assert.IsFalse(so.FindProperty("m_AutomaticallyInstantiateInEditorOnly").boolValue);
        Assert.IsNotNull(so.FindProperty("m_SimulatorPrefab").objectReferenceValue);
    }

    [Test] public void Standalone_HasNoXRLoader()
    {
        var gs = XRGeneralSettingsPerBuildTarget.XRGeneralSettingsForBuildTarget(BuildTargetGroup.Standalone);
        int loaders = gs == null || gs.Manager == null ? 0 : gs.Manager.activeLoaders.Count;
        Assert.AreEqual(0, loaders);
    }

    [Test] public void InputHandling_IsBoth() =>
        StringAssert.Contains("activeInputHandler: 2", File.ReadAllText("ProjectSettings/ProjectSettings.asset"));
}
