using UnityEngine;

public static class ModelUtil
{
    public static Bounds GetBounds(GameObject go)
    {
        var rs = go.GetComponentsInChildren<Renderer>();
        if (rs.Length == 0) return new Bounds(go.transform.position, Vector3.one);
        Bounds b = rs[0].bounds;
        foreach (var r in rs) b.Encapsulate(r.bounds);
        return b;
    }

    // Створює Holder, кладе в нього модель так, що центр моделі = початок Holder.
    // fitScale = масштаб Holder, при якому найбільша сторона = targetSize метрів.
    public static Transform SpawnCentered(GameObject prefab, Transform parent, Vector3 worldPos,
                                          float targetSize, bool autoFit, out Vector3 fitScale)
    {
        var holder = new GameObject(prefab.name + "_Holder").transform;
        if (parent != null) holder.SetParent(parent, false);
        holder.position = worldPos;
        holder.rotation = Quaternion.identity;

        var model = Object.Instantiate(prefab, holder);
        model.transform.localPosition = Vector3.zero;
        model.transform.localRotation = Quaternion.identity;

        Bounds b = GetBounds(model);
        model.transform.position += holder.position - b.center;

        float ext = Mathf.Max(b.size.x, b.size.y, b.size.z);
        if (ext < 0.0001f) ext = 1f;
        fitScale = autoFit ? Vector3.one * (targetSize / ext) : Vector3.one * targetSize;
        return holder;
    }
}