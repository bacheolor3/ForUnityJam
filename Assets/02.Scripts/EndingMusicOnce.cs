using UnityEngine;

public class EndingMusicOnce : MonoBehaviour
{
    void Start()
    {
        if (MusicManager.Instance)
        {
            var src = MusicManager.Instance.GetComponent<AudioSource>();
            if (src)
            {
                src.loop = false;   // 엔딩에서만 루프 끔
                if (!src.isPlaying) src.Play(); // 혹시 멈춰있으면 1회 재생
            }
        }
    }
}