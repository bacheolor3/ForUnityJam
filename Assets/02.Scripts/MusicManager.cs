using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    [Header("Audio Source Settings")]
    [SerializeField] private AudioSource musicSource;
    [Range(0f, 1f)] [SerializeField] private float startVolume = 1f;
    [SerializeField] private float defaultFadeTime = 1.5f;

    [Header("Scene-specific music clips")]
    public AudioClip titleMusic;
    public AudioClip mainMusic;
    public AudioClip endingMusic;

    private bool _fading;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (!musicSource) musicSource = GetComponent<AudioSource>();
        if (musicSource)
        {
            musicSource.loop = true;
            musicSource.volume = startVolume;
        }

        // 씬이 바뀔 때마다 자동 호출
        SceneManager.sceneLoaded += OnSceneLoaded;

        PlaySceneMusic(SceneManager.GetActiveScene().name);
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        // 첫 씬(Title)용 음악 재생
        PlaySceneMusic(SceneManager.GetActiveScene().name);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlaySceneMusic(scene.name);
    }

    private void PlaySceneMusic(string sceneName)
    {
        AudioClip target = null;

        if (sceneName.Contains("Title")) target = titleMusic;
        else if (sceneName.Contains("Main")) target = mainMusic;
        else if (sceneName.Contains("Ending"))
        {
            target = endingMusic;
        }

        if (!musicSource || !target) return;

        // 1) 처음 실행 등 clip이 비어있으면 바로 세팅+재생
        if (musicSource.clip == null)
        {
            musicSource.clip = target;
            musicSource.volume = startVolume;
            musicSource.loop = true;
            musicSource.Play();
            return;
        }

        // 2) 이미 같은 클립이지만 멈춰있으면(Play On Awake 꺼짐 등) 강제로 재생
        if (musicSource.clip == target)
        {
            if (!musicSource.isPlaying)
            {
                musicSource.volume = startVolume;
                musicSource.loop = true;
                musicSource.Play();
            }
            return;
        }

        // 3) 다른 클립이면 페이드 스왑
        StartCoroutine(SwapMusicRoutine(target, defaultFadeTime));
    }


    private IEnumerator SwapMusicRoutine(AudioClip newClip, float fadeTime)
    {
        if (!musicSource) yield break;

        _fading = true;
        float t = 0f;
        float v0 = musicSource.volume;

        // 페이드 아웃
        while (t < fadeTime)
        {
            t += Time.unscaledDeltaTime;
            musicSource.volume = Mathf.Lerp(v0, 0f, t / fadeTime);
            yield return null;
        }

        musicSource.Stop();
        musicSource.clip = newClip;
        musicSource.Play();

        // 페이드 인
        t = 0f;
        while (t < fadeTime)
        {
            t += Time.unscaledDeltaTime;
            musicSource.volume = Mathf.Lerp(0f, startVolume, t / fadeTime);
            yield return null;
        }

        musicSource.volume = startVolume;
        _fading = false;
    }
}
