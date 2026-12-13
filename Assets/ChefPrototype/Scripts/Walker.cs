using UnityEngine;

// 單一路人：往一個方向走，走出街道就換一個新的
public class Walker : MonoBehaviour
{
    public AmbientCrowd crowd;
    public float direction = 1f;
    public float speed = 1.2f;

    void Update()
    {
        transform.position += Vector3.right * direction * speed * Time.deltaTime;
        if (Mathf.Abs(transform.position.x) > crowd.halfWidth + 0.5f) crowd.Respawn(this);
    }
}
