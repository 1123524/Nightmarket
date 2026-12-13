using UnityEngine;

// 夜市的配置：三排攤位形成兩條街，盡頭用廣場連起來
//
//   [左排] 美食街 [中排 背對背] 老街 [右排]
//   入口 ↑                        ↓ 出口
//            盡頭廣場（另一個出入口）
public static class MarketLayout
{
    public const float StreetAX = -6.1f;      // 美食街（入口）
    public const float StreetBX = 6.1f;       // 老街（出口）
    public const float WalkHalfWidth = 2.6f;  // 街道可以走的半寬
    public const float FirstStallZ = 3f;
    public const float StallSpacing = 6f;
    public const float GateZ = 0.3f;          // 兩條街街口的牌樓
    public const float EntranceZ = -13f;      // 入口廣場外側的大牌樓（玩家從這裡進來）
    public const float PlazaDepth = 12f;

    public static int StallsPerRow => MarketData.Left.Length;
    public static float LastStallZ => FirstStallZ + (StallsPerRow - 1) * StallSpacing;
    public static float PlazaStartZ => LastStallZ + 3.5f;
    public static float PlazaEndZ => PlazaStartZ + PlazaDepth;   // 廣場另一頭的出入口

    // 每一排攤位的位置和朝向（攤位正面朝向街道）
    public static float RowX(int row)
    {
        switch (row)
        {
            case 0: return StreetAX - 4.6f;
            case 1: return -1.5f;
            case 2: return 1.5f;
            default: return StreetBX + 4.6f;
        }
    }

    public static float RowYaw(int row) => row == 0 || row == 2 ? 90f : -90f;

    public static Vector3 StallPosition(int row, int index) => new Vector3(RowX(row), 0f, FirstStallZ + index * StallSpacing);

    // 玩家可以走的範圍：入口廣場＋兩條街＋盡頭廣場
    static Rect[] zones;
    public static Rect[] WalkZones => zones ?? (zones = new[]
    {
        Rect.MinMaxRect(StreetAX - WalkHalfWidth - 1f, EntranceZ - 3f, StreetBX + WalkHalfWidth + 1f, 0.5f),
        Rect.MinMaxRect(StreetAX - WalkHalfWidth, 0f, StreetAX + WalkHalfWidth, PlazaStartZ + 1f),
        Rect.MinMaxRect(StreetBX - WalkHalfWidth, 0f, StreetBX + WalkHalfWidth, PlazaStartZ + 1f),
        Rect.MinMaxRect(StreetAX - WalkHalfWidth, PlazaStartZ - 0.5f, StreetBX + WalkHalfWidth, PlazaEndZ + 3f),
    });

    // 回傳離 p 最近、可以走的點
    public static Vector3 ClampToWalkable(Vector3 p)
    {
        var xz = new Vector2(p.x, p.z);
        foreach (var r in WalkZones) if (r.Contains(xz)) return p;
        Vector2 best = xz;
        float bestDist = float.MaxValue;
        foreach (var r in WalkZones)
        {
            var c = new Vector2(Mathf.Clamp(xz.x, r.xMin, r.xMax), Mathf.Clamp(xz.y, r.yMin, r.yMax));
            float d = (c - xz).sqrMagnitude;
            if (d < bestDist) { bestDist = d; best = c; }
        }
        return new Vector3(best.x, p.y, best.y);
    }

    // XR 頭部跑出可走範圍時，XR Origin 要往回推多少（只算水平）
    // 頭的高度範圍（模擬器 Q/E 會上下移動頭，不能穿進屋頂或地板）
    public const float MinHeadHeight = 1.2f, MaxHeadHeight = 2.0f;
    public static float HeightCorrection(float headY) => Mathf.Clamp(headY, MinHeadHeight, MaxHeadHeight) - headY;

    public static Vector3 OriginCorrection(Vector3 headPos)
    {
        var d = ClampToWalkable(headPos) - headPos;
        d.y = HeightCorrection(headPos.y);
        return d;
    }

    // 在出口附近：入口廣場的大牌樓外，或盡頭廣場的另一頭
    public static bool IsAtExit(Vector3 p) => p.z < EntranceZ - 1f || p.z > PlazaEndZ + 1f;
}
