using UnityEngine;

// 飲料機按鈕
public class Dispenser : MonoBehaviour, IClickable, IHoverInfo
{
    public DrinkPart part;
    public DrinkStation station;
    public string displayName;

    public void OnClick(DragController drag, Vector3 point)
    {
        station.Dispense(part, transform.position);
        StopAllCoroutines();
        StartCoroutine(Bounce());
    }

    System.Collections.IEnumerator Bounce()
    {
        Vector3 s = transform.localScale;
        for (float t = 0f; t < 1f; t += Time.deltaTime * 6f)
        {
            transform.localScale = s * (1f - 0.08f * Mathf.Sin(t * Mathf.PI));
            yield return null;
        }
        transform.localScale = s;
    }

    public string HoverText => displayName + "（點一下加入杯子）";
}
