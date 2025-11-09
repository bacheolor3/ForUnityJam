using UnityEngine;

[RequireComponent(typeof(Collider))]
public class CollectibleItem : MonoBehaviour
{
    [Tooltip("들릴 때/놓을 때 함께 제어할 모든 콜라이더/리짓바디 (자식 포함)")]
    private Collider[] _allCols;
    private Rigidbody[] _allRBs;

    void Awake()
    {
        // 루트 + 모든 자식에서 싹 다 모아서 관리
        _allCols = GetComponentsInChildren<Collider>(includeInactive: true);
        _allRBs  = GetComponentsInChildren<Rigidbody>(includeInactive: true);
    }

    void Reset()
    {
        // 루트에도 콜라이더 하나는 있어야 RequireComponent 통과
        var col = GetComponent<Collider>();
        col.isTrigger = false;
        gameObject.tag = "Collectible";
    }

    public void OnPickedUp(Transform parent)
    {
        // 모든 리짓바디 정지
        if (_allRBs != null)
        {
            foreach (var rb in _allRBs)
            {
                if (!rb) continue;
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                rb.isKinematic = true;
                rb.detectCollisions = false;
            }
        }

        // 모든 콜라이더 꺼서 월드와 충돌하지 않게
        if (_allCols != null)
        {
            foreach (var c in _allCols)
            {
                if (!c) continue;
                c.enabled = false;
            }
        }

        // 손 소켓으로 붙이기
        transform.SetParent(parent);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }

    public void OnDropped(Vector3 worldPos)
    {
        // 부모 해제 + 위치 놓기
        transform.SetParent(null);
        transform.position = worldPos;

        // 콜라이더/리짓바디 원복
        if (_allCols != null)
        {
            foreach (var c in _allCols)
            {
                if (!c) continue;
                c.enabled = true;
            }
        }
        if (_allRBs != null)
        {
            foreach (var rb in _allRBs)
            {
                if (!rb) continue;
                rb.isKinematic = false;
                rb.detectCollisions = true;
            }
        }
    }
}
