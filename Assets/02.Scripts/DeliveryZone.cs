using UnityEngine;

public class DeliveryZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        var pickup = other.GetComponentInParent<PlayerPickup>();
        if (pickup == null) return;

        int count = pickup.CarryCount;
        if (count <= 0) return;

        int delivered = pickup.DeliverAll();                 // 전부 제거
        GameFlowManager.Instance.AddDelivered(delivered);    // 누적 카운트 + 엔딩 체크
    }
}
