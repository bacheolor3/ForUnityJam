using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class EndingMusic : MonoBehaviour
{
    public AudioClip happyMusic;
    public float fadeInTime = 2f;

    private AudioSource source;

    void Start()
    {
        source = GetComponent<AudioSource>();
        source.clip = happyMusic;
        source.volume = 0f;
        source.loop = true;
        source.Play();
        StartCoroutine(FadeInMusic());
    }

    IEnumerator FadeInMusic()
    {
        float t = 0f;
        while (t < fadeInTime)
        {
            t += Time.deltaTime;
            source.volume = Mathf.Lerp(0f, 1f, t / fadeInTime);
            yield return null;
        }
        source.volume = 1f;
    }
}
