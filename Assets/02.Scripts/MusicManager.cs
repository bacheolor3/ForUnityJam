using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    [SerializeField] private AudioSource musicSource;
    [Range(0f, 1f)][SerializeField] private float startVolume = 1f;

    [SerializeField] private float defaultFadeOut = 1.5f;

    private bool _fading;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (!musicSource) musicSource = GetComponent<AudioSource>();
        if (musicSource)
        {
            musicSource.volume = startVolume;
            if (!musicSource.isPlaying)
            {
                musicSource.Play();
            }
        }
    }

    public void FadeOut(float duration = -1f)
    {
        if (duration <= 0f)
        {
            duration = defaultFadeOut;
        }
        if (!_fading && musicSource)
        {
            StartCoroutine(FadeOutRoutine(duration));
        }
    }

    public void FadeOutAndLoad(string sceneName, float duration = -1f)
    {
        if (duration <= 0)
        {
            duration = defaultFadeOut;
        }
        if (musicSource)
        {
            StartCoroutine(FadeOutAndLoadRoutine(sceneName, duration));
        }
        else
        {
            SceneManager.LoadScene(sceneName);
        }
    }

    private IEnumerator FadeOutRoutine(float duration)
    {
        _fading = true;
        float t = 0f;
        float v0 = musicSource.volume;

        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            musicSource.volume = Mathf.Lerp(v0, 0f, t / duration);
            yield return null;
        }
        musicSource.volume = 0f;
        musicSource.Stop();
        _fading = false;
    }

    private IEnumerator FadeOutAndLoadRoutine(string sceneName, float duration)
    {
        yield return FadeOutRoutine(duration);
        SceneManager.LoadScene(sceneName);
    }
}
