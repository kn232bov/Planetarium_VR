using System.Collections;
using UnityEngine;

public class ScaleAppear : MonoBehaviour
{
    static float EaseOutBack(float t)
    {
        const float c1 = 1.20158f, c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
    }

    public IEnumerator Play(Vector3 target, float duration = 1.2f)
    {
        transform.localScale = Vector3.zero;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(0.05f, duration);
            transform.localScale = target * EaseOutBack(Mathf.Clamp01(t));
            yield return null;
        }
        transform.localScale = target;
    }

    public IEnumerator Hide(float duration = 0.5f)
    {
        Vector3 start = transform.localScale;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(0.05f, duration);
            float k = Mathf.Clamp01(t);
            transform.localScale = start * (1f - k * k);
            yield return null;
        }
        transform.localScale = Vector3.zero;
    }
}