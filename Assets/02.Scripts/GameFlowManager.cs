using UnityEngine;
using UnityEngine.SceneManagement;

public class GameFlowManager : MonoBehaviour
{
    public static GameFlowManager Instance { get; private set; }

    [Header("목표/진척")]
    public int targetCount = 3;                 // 필요한 아이템 수
    public int deliveredCount = 0;

    [Header("엔딩 씬 이름")]
    public string endingSceneName = "EndingScene";

    // (기존 호환 필드 – 삭제해도 무방)
    public bool isCarrying;
    public CollectibleItem carriedItem;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    // 기존 코드 호환용(사용 안 해도 됨)
    public void SetCarryState(bool carrying, CollectibleItem item)
    {
        isCarrying = carrying;
        carriedItem = item;
    }

    /// <summary>문에 들어올 때 전달된 개수만큼 누적</summary>
    public void AddDelivered(int n)
    {
        deliveredCount += n;

        if (deliveredCount >= targetCount)
        {
            // 페이드 전환 사용 시: FindObjectOfType<FadeTransition>()?.FadeOutAndLoad(endingSceneName);
            SceneManager.LoadScene(endingSceneName);
        }
    }
}
