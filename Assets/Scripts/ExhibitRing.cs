using UnityEngine;

public class ExhibitRing : MonoBehaviour
{
    public float radius = 8.4f;
    [Tooltip("Кут проходу, з якого починаємо (180 = прохід на -Z, звідки заходить гравець)")]
    public float firstPassageAngle = 180f;
    [Tooltip("Половина вільної зони навколо кожного проходу, градуси")]
    public float passageHalfGap = 15f;

    [ContextMenu("Build All And Arrange")]
    public void BuildAll()
    {
        foreach (var e in GetComponentsInChildren<Exhibit>()) e.Build();
        Arrange();
    }

    [ContextMenu("Arrange")]
    public void Arrange()
    {
        int n = transform.childCount;
        if (n == 0) return;

        float arcLen = 90f - 2f * passageHalfGap;
        int baseCount = n / 4, extra = n % 4;
        int index = 0;
        for (int q = 0; q < 4; q++)
        {
            int count = baseCount + (q < extra ? 1 : 0);
            float arcStart = firstPassageAngle + q * 90f + passageHalfGap;
            for (int j = 0; j < count; j++)
            {
                float deg = arcStart + (j + 0.5f) / count * arcLen;
                Place(transform.GetChild(index++), deg);
            }
        }
    }

    void Place(Transform c, float deg)
    {
        float a = deg * Mathf.Deg2Rad;
        c.localPosition = new Vector3(Mathf.Sin(a) * radius, 0f, Mathf.Cos(a) * radius);
        Vector3 toCenter = -new Vector3(c.localPosition.x, 0f, c.localPosition.z);
        c.localRotation = Quaternion.LookRotation(toCenter);   // лицем до центру залу
    }
}