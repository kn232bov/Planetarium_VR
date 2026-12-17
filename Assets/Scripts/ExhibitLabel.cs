using System.Text;
using TMPro;
using UnityEngine;

public class ExhibitLabel : MonoBehaviour
{
    public TMP_Text text;

    void Start()
    {
        var exhibit = GetComponentInParent<Exhibit>();
        if (exhibit == null || DatabaseService.Instance == null) return;

        var o = DatabaseService.Instance.Get(exhibit.key);
        if (o == null) { text.text = exhibit.key; return; }

        var sb = new StringBuilder();
        sb.Append("<size=130%><b>").Append(o.Name).Append("</b></size>\n");
        sb.Append("<color=#8FD3FF>").Append(o.Type).Append("</color>\n");
        Line(sb, "Diameter", o.Diameter);
        Line(sb, "Distance", o.Distance);
        text.text = sb.ToString().TrimEnd();
    }

    static void Line(StringBuilder sb, string label, string value)
    {
        if (string.IsNullOrEmpty(value) || value == "-") return;
        sb.Append(label).Append(": ").Append(value).Append('\n');
    }
}