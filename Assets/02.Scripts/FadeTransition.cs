using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FadeTransition : MonoBehaviour
{
    [SerializeField] private Image fadeImage;
    [SerializeField] private float fadeDuration = 0.8f;
    [SerializeField] private bool blockInputDuringFade = true;

    private bool _isTransitioning;

    void Awake()
    {
        if (fadeImage)
        {
            var c = fadeImage.color;
            c.a = 0f;
            fadeImage.color = c;
            fadeImage.raycastTarget = false;
            
        }
    }

    public void OnClickGoTo(string sceneName)
    {
        if (_isTransitioning) return;
        StartCoroutine(FadeOutAndLoad(sceneName));
    }

    private IEnumerator FadeOutAndLoad(string sceneName)
    {
        _isTransitioning = true;
        

        if (fadeImage == null)
        {
            Debug.Log("Fade image is not assigned");
            SceneManager.LoadScene(sceneName);
            yield break;
        }

        fadeImage.raycastTarget = blockInputDuringFade;
        float t = 0f;
        Color c = fadeImage.color;
        Color target = new Color(c.r, c.g, c.b, 1f);

        while(t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;
            float a = Mathf.Clamp01(t / fadeDuration);
            fadeImage.color = Color.Lerp(c, target, a);
            yield return null;
        }

        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);

        while (!op.isDone)
        {
            yield return null;
        }

        fadeImage.raycastTarget = false;

        yield return op;
    }
}
