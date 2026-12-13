using System.Collections.Generic;
using UnityEngine;

// 安排客人上門：最多同時 3 位，越晚越多人、點越多
public class CustomerManager : MonoBehaviour
{
    public GameObject[] characterModels;
    public RuntimeAnimatorController controller;
    public float characterScale = 0.6f;
    public Transform[] slots;               // 櫃台前的三個位置
    public float streetZ = 2.4f;
    public float streetHalfWidth = 8f;

    public float firstCustomerDelay = 1.5f;
    public Vector2 spawnIntervalStart = new Vector2(7f, 10f);
    public Vector2 spawnIntervalEnd = new Vector2(3.5f, 6f);
    public float basePatience = 40f;
    public float patiencePerExtraItem = 14f;

    Customer[] occupants;
    float timer;

    void Awake()
    {
        occupants = new Customer[slots.Length];
        timer = firstCustomerDelay;
    }

    void Update()
    {
        var game = NMGame.Instance;
        if (!game.IsPlaying || game.TimeLeft <= 0f) return;

        timer -= Time.deltaTime;
        if (timer > 0f) return;

        int free = FreeSlotIndex();
        if (free < 0) { timer = 1f; return; }

        Spawn(free, game.Progress);
        Vector2 range = Vector2.Lerp(spawnIntervalStart, spawnIntervalEnd, game.Progress);
        timer = Random.Range(range.x, range.y);
    }

    int FreeSlotIndex()
    {
        var free = new List<int>();
        for (int i = 0; i < occupants.Length; i++) if (occupants[i] == null) free.Add(i);
        return free.Count == 0 ? -1 : free[Random.Range(0, free.Count)];
    }

    void Spawn(int slotIndex, float progress)
    {
        // 點餐：越晚越可能點兩樣
        int count = Random.value < Mathf.Lerp(0.15f, 0.55f, progress) ? 2 : 1;
        var order = new List<FoodType>();
        for (int i = 0; i < count; i++) order.Add((FoodType)Random.Range(0, 3));

        var model = characterModels[Random.Range(0, characterModels.Length)];
        var go = Instantiate(model);
        go.name = "Customer";
        go.transform.localScale = Vector3.one * characterScale;
        var animator = go.GetComponent<Animator>();
        if (animator == null) animator = go.AddComponent<Animator>();
        animator.runtimeAnimatorController = controller;
        animator.applyRootMotion = false;

        // 外層物件負責碰撞，模型縮放不影響
        var root = new GameObject("Customer");
        go.transform.SetParent(root.transform, false);
        var col = root.AddComponent<CapsuleCollider>();
        col.center = new Vector3(0f, 0.85f, 0f);
        col.height = 1.7f;
        col.radius = 0.4f;
        var customer = root.AddComponent<Customer>();

        bool fromLeft = Random.value < 0.5f;
        Vector3 slotPos = slots[slotIndex].position;
        var path = new[]
        {
            new Vector3(fromLeft ? -streetHalfWidth : streetHalfWidth, 0f, streetZ),
            new Vector3(slotPos.x, 0f, streetZ),
            slotPos,
        };
        float patience = basePatience + (count - 1) * patiencePerExtraItem;
        customer.Init(this, slotIndex, order, patience, path);
        occupants[slotIndex] = customer;
    }

    public void FreeSlot(int index)
    {
        occupants[index] = null;
    }

    public Vector3[] ExitPath(Vector3 from)
    {
        float side = Random.value < 0.5f ? -1f : 1f;
        return new[]
        {
            new Vector3(from.x, 0f, streetZ),
            new Vector3(side * streetHalfWidth, 0f, streetZ),
        };
    }
}
