using UnityEngine;

// 攤位：玩家看著它按 E 就會打開商店（或小遊戲）
public class Stall : MonoBehaviour
{
    public int row;        // 0 美食街左、1 美食街右、2 老街左、3 老街右
    public int index;
    public MiniGame miniGame;

    public StallInfo Info => MarketData.Rows[row][index];

    public string Prompt
    {
        get
        {
            switch (Info.kind)
            {
                case StallKind.Facility: return FacilityPrompt;
                case StallKind.Game: return $"【左鍵】玩{Info.name}（NT${MarketData.GamePrice}）\n<size=28><color=#CCCCCC>Click to play {Info.En}</color></size>";
                case StallKind.Goods: return $"【左鍵】逛逛 {Info.name}\n<size=28><color=#CCCCCC>Click to browse {Info.En}</color></size>";
                default: return $"【左鍵】看看 {Info.name} 賣什麼\n<size=28><color=#CCCCCC>Click to see {Info.En}</color></size>";
            }
        }
    }

    public void Interact()
    {
        AudioManager.Play("click");
        if (Info.kind == StallKind.Facility) MarketGame.Instance.UseFacility(this);
        else MarketGame.Instance.OpenStall(this);
    }

    string FacilityPrompt
    {
        get
        {
            switch (Info.facility)
            {
                case FacilityType.Dining: return "【左鍵】坐下來休息一下（幫助消化）\n<size=28><color=#CCCCCC>Click to sit and rest</color></size>";
                case FacilityType.Bench: return "【左鍵】坐在長椅上休息\n<size=28><color=#CCCCCC>Click to rest on the bench</color></size>";
                case FacilityType.Temple: return "【左鍵】拜拜求平安\n<size=28><color=#CCCCCC>Click to pray at the temple</color></size>";
                case FacilityType.PhotoWall: return "【左鍵】拍照打卡（存一張截圖）\n<size=28><color=#CCCCCC>Click to take a photo</color></size>";
                default: return "公廁\n<size=28><color=#CCCCCC>Restroom</color></size>";
            }
        }
    }
}
