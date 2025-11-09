using UnityEngine;
using System.Collections;

public class EndMusicAndQuit : MonoBehaviour
{
    [Header("음악 페이드아웃 시간(초)")]
    public float fadeOutTime = 2f;

    void Start()
    {
        var mm = MusicManager.Instance;
        if (!mm) { QuitNow(); return; }

        var src = mm.GetComponent<AudioSource>();
        if (!src || !src.clip) { QuitNow(); return; }

        // 엔딩에서 반복 금지
        src.loop = false;

        // 코루틴 시작
        StartCoroutine(WaitEndThenFadeAndQuit(src));
    }

    IEnumerator WaitEndThenFadeAndQuit(AudioSource src)
    {
        // 남은 재생 시간 = (클립 전체길이 - 현재 위치) - 페이드구간
        float remaining = (src.clip.length - src.time) - fadeOutTime;
        if (remaining > 0f)
            yield return new WaitForSecondsRealtime(remaining); // 타임스케일 0이어도 진행

        // 페이드아웃
        float startVol = src.volume;
        float t = 0f;
        while (t < fadeOutTime)
        {
            t += Time.unscaledDeltaTime; // 타임스케일 무시
            src.volume = Mathf.Lerp(startVol, 0f, t / fadeOutTime);
            yield return null;
        }
        src.volume = 0f;
        src.Stop();

        QuitNow();
    }

    void QuitNow()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // 에디터에서 정지
#else
        Application.Quit(); // 빌드에서 종료
#endif
    }
}
