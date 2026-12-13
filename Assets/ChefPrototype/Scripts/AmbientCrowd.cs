using UnityEngine;

// 背景逛夜市的路人：在街道上來回走動
public class AmbientCrowd : MonoBehaviour
{
    public GameObject[] characterModels;
    public RuntimeAnimatorController controller;
    public float characterScale = 0.6f;
    public int count = 10;
    public float halfWidth = 14f;
    public Vector2 zRange = new Vector2(3.6f, 5.4f);

    void Start()
    {
        for (int i = 0; i < count; i++) SpawnWalker(Random.Range(-halfWidth, halfWidth));
    }

    void SpawnWalker(float x)
    {
        var go = Instantiate(characterModels[Random.Range(0, characterModels.Length)]);
        go.transform.localScale = Vector3.one * characterScale;
        var animator = go.GetComponent<Animator>();
        if (animator == null) animator = go.AddComponent<Animator>();
        animator.runtimeAnimatorController = controller;
        animator.applyRootMotion = false;
        animator.SetBool("Walking", true);

        var w = go.AddComponent<Walker>();
        w.crowd = this;
        w.direction = Random.value < 0.5f ? -1f : 1f;
        w.speed = Random.Range(0.9f, 1.4f);
        animator.speed = w.speed / 1.2f;
        go.transform.position = new Vector3(x, 0f, Random.Range(zRange.x, zRange.y));
        go.transform.rotation = Quaternion.LookRotation(Vector3.right * w.direction);
    }

    public void Respawn(Walker w)
    {
        Destroy(w.gameObject);
        SpawnWalker(-w.direction * halfWidth);
    }
}
