using System.Collections.Generic;
using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    [Header("스폰할 프리팹들 (각각 1개씩)")]
    public List<GameObject> itemPrefabs; // 5개 넣기

    [Header("스폰 범위(Box)")]
    public Vector3 boxCenter = Vector3.zero;
    public Vector3 boxSize = new Vector3(40, 0, 40);

    [Header("지면 레이어 (레이캐스트로 높이 맞춤)")]
    public LayerMask groundMask = ~0;
    public float castHeight = 100f;
    public float minSpacing = 2.0f; // 아이템 간 최소 간격

    [Header("시드 고정 옵션")]
    public int randomSeed = 0;
    public bool useFixedSeed = false;

    private readonly List<Vector3> _spawned = new();

    void Start()
    {
        if (useFixedSeed) Random.InitState(randomSeed);

        foreach (var prefab in itemPrefabs)
        {
            var pos = FindValidPosition();
            if (pos == null) { Debug.LogWarning("유효한 위치를 못 찾음"); continue; }

            var go = Instantiate(prefab, pos.Value, Quaternion.identity);
            _spawned.Add(pos.Value);

            // CollectibleItem 스크립트가 프리팹에 없다면 자동 붙이기
            if (!go.GetComponent<CollectibleItem>()) go.AddComponent<CollectibleItem>();
        }
    }

    Vector3? FindValidPosition(int maxTry = 60)
    {
        for (int i = 0; i < maxTry; i++)
        {
            var half = boxSize * 0.5f;

            // 스폰 박스의 XZ 범위 안에서 랜덤 선택
            var local = new Vector3(
                Random.Range(-half.x, half.x),
                0f,
                Random.Range(-half.z, half.z)
            );

            // 박스의 최상단에서 약간 더 위로 오프셋
            Vector3 worldPos = transform.TransformPoint(boxCenter + local);
            worldPos.y += boxSize.y * 0.5f + 2.0f; // ‘위로 2m’ 여유, 중력으로 자연스레 떨어짐

            // 간격 검사 (중복 스폰 방지)
            bool farEnough = true;
            foreach (var s in _spawned)
                if ((s - worldPos).sqrMagnitude < minSpacing * minSpacing)
                {
                    farEnough = false;
                    break;
                }

            if (farEnough)
            {
                // 디버그 시각화
                Debug.DrawLine(worldPos, worldPos + Vector3.down * 3f, Color.yellow, 3f);
                return worldPos;
            }
        }
        return null;
    }


    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0, 0.7f, 1, 0.2f);
        var m = Gizmos.matrix;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawCube(boxCenter + Vector3.up * 0.05f, new Vector3(boxSize.x, 0.1f, boxSize.z));
        Gizmos.matrix = m;
    }
}
