using System.Collections;
using UnityEngine;

public class ScreenFader : MonoBehaviour
{
    public Renderer fadeRenderer;
    Material mat;

    void Awake()
    {
        mat = fadeRenderer.material;
        SetAlpha(0f);
    }

    void SetAlpha(float a)
    {
        Color c = mat.color;
        c.a = a;
        mat.color = c;
        fadeRenderer.enabled = a > 0.001f;
    }

    public IEnumerator Fade(float to, float duration)
    {
        float from = mat.color.a, t = 0f;
        fadeRenderer.enabled = true;
        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(0.01f, duration);
            SetAlpha(Mathf.Lerp(from, to, Mathf.Clamp01(t)));
            yield return null;
        }
        SetAlpha(to);
    }
}