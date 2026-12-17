using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;

public class InfoPanel : MonoBehaviour
{
    public CanvasGroup group;
    public TMP_Text title, body, stats;

    void Awake() { group.alpha = 0f; }

    public void Show(CelestialObject o)
    {
        title.text = o.Name;
        body.text = o.Description;

        var sb = new StringBuilder();
        Line(sb, "Type", o.Type);
        Line(sb, "Diameter", o.Diameter);
        Line(sb, "Mass", o.Mass);
        Line(sb, "Distance", o.Distance);
        Line(sb, "Orbital period", o.OrbitalPeriod);
        Line(sb, "Rotation period", o.RotationPeriod);
        Line(sb, "Temperature", o.Temperature);
        stats.text = sb.ToString().TrimEnd();

        StopAllCoroutines();
        StartCoroutine(Fade(1f));
    }

    public void Hide() { StopAllCoroutines(); StartCoroutine(Fade(0f)); }

    static void Line(StringBuilder sb, string label, string value)
    {
        if (string.IsNullOrEmpty(value) || value == "-") return;
        sb.Append("<color=#8FD3FF>").Append(label).Append(":</color> ").Append(value).Append('\n');
    }

    IEnumerator Fade(float to)
    {
        while (!Mathf.Approximately(group.alpha, to))
        {
            group.alpha = Mathf.MoveTowards(group.alpha, to, Time.deltaTime * 3f);
            yield return null;
        }
    }
}