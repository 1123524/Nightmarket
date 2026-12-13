using UnityEngine;

// 共用的半透明、不受光材質（Sprites/Default；場景裡的粒子材質也用它，打包時一定會包含）
public static class EffectMaterials
{
    static Material unlit;

    public static Material Unlit
    {
        get
        {
            if (unlit == null) unlit = new Material(Shader.Find("Sprites/Default"));
            return unlit;
        }
    }
}
