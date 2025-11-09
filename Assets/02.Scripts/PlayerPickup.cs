using System.Collections.Generic;
using UnityEngine;

public class PlayerPickup : MonoBehaviour
{
    [Header("소켓(등/허리 등 3곳)")]
    public Transform[] carrySockets;          // 크기 3 권장

    [Header("상호작용")]
    public float interactRadius = 2.0f;
    public LayerMask itemMask;
    public KeyCode pickKey = KeyCode.E;

    // 현재 들고 있는 아이템들
    private readonly List<CollectibleItem> carryingItems = new List<CollectibleItem>();
    public int CarryCount => carryingItems.Count;
    public bool HasFreeSlot => carryingItems.Count < carrySockets.Length;

    void Update()
    {
        if (Input.GetKeyDown(pickKey))
        {
            if (HasFreeSlot) TryPick();
        }
    }

    void TryPick()
    {
        // 근처 CollectibleItem 찾기
        var hits = Physics.OverlapSphere(transform.position, interactRadius, itemMask);
        CollectibleItem target = null;
        float best = float.MaxValue;

        foreach (var h in hits)
        {
            var c = h.GetComponentInParent<CollectibleItem>();
            if (!c) continue;
            // 이미 들고 있는 건 스킵
            if (carryingItems.Contains(c)) continue;

            float d = (c.transform.position - transform.position).sqrMagnitude;
            if (d < best) { best = d; target = c; }
        }

        if (target == null || !HasFreeSlot) return;

        int slot = carryingItems.Count;                 // 0,1,2 순서로 사용
        target.OnPickedUp(carrySockets[slot]);          // 소켓에 부착(물리/충돌 OFF)
        carryingItems.Add(target);

        // 기존 호환 (안 써도 무방)
        GameFlowManager.Instance.SetCarryState(true, target);
    }

    /// <summary>문(DeliveryZone)에서 호출: 들고 있는 전부를 전달/제거하고 개수 리턴</summary>
    public int DeliverAll()
    {
        int n = carryingItems.Count;
        for (int i = 0; i < n; i++)
        {
            var it = carryingItems[i];
            if (it) Destroy(it.gameObject);
        }
        carryingItems.Clear();

        // 호환
        GameFlowManager.Instance.SetCarryState(false, null);
        return n;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1, 1, 0, 0.25f);
        Gizmos.DrawSphere(transform.position, interactRadius);
    }
}
