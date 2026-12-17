using UnityEngine;

public class Exhibit : MonoBehaviour
{
    public string key;                       // ключ з БД: sun, earth, black_hole ...
    public GameObject prefab;
    public bool autoFit = true;              // true: size = найбільша сторона в метрах; false: size = множник масштабу
    public float size = 0.8f;
    public float pedestalHeight = 0.8f;
    public float pedestalDiameter = 0.8f;
    public float gap = 0.15f;                // зазор між постаментом і низом моделі
    public Material pedestalMaterial;
    public GameObject labelPrefab;
    public Vector3 labelOffset = new Vector3(0f, 0.65f, 0.8f);

    // УВАГА: Build видаляє всі дочірні об'єкти й створює їх заново.
    [ContextMenu("Build")]
    public void Build()
    {
        if (Application.isPlaying) return;

        for (int i = transform.childCount - 1; i >= 0; i--)
            DestroyImmediate(transform.GetChild(i).gameObject);

        // постамент
        var ped = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        ped.name = "Pedestal";
        DestroyImmediate(ped.GetComponent<Collider>());
        ped.transform.SetParent(transform, false);
        ped.transform.localPosition = new Vector3(0f, pedestalHeight * 0.5f, 0f);
        ped.transform.localScale = new Vector3(pedestalDiameter, pedestalHeight * 0.5f, pedestalDiameter);
        if (pedestalMaterial != null) ped.GetComponent<Renderer>().sharedMaterial = pedestalMaterial;

        // модель
        if (prefab != null)
        {
            Vector3 startPos = transform.position + Vector3.up * (pedestalHeight + gap + 0.5f);
            Vector3 fit;
            Transform holder = ModelUtil.SpawnCentered(prefab, transform, startPos, size, autoFit, out fit);
            holder.name = "Model";
            holder.localRotation = Quaternion.identity;
            holder.localScale = fit;

            // піднімаємо так, щоб низ моделі стояв над постаментом
            Bounds b = ModelUtil.GetBounds(holder.gameObject);
            float wantedBottom = transform.position.y + pedestalHeight + gap;
            holder.position += Vector3.up * (wantedBottom - b.min.y);
        }

        // табличка
        if (labelPrefab != null)
        {
            var label = Instantiate(labelPrefab, transform);
            label.name = "Label";
            label.transform.localPosition = labelOffset;
            label.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        }

#if UNITY_EDITOR
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
#endif
    }
}