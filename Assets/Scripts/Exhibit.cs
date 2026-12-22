using System.Collections.Generic;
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
    [Range(8, 128)]
    public int segments = 48;                // кількість ребер по колу (замість 20 у стандартного)
    public Material pedestalMaterial;
    public Material glowMaterial;
    public GameObject labelPrefab;
    public Vector3 labelOffset = new Vector3(0f, 0.65f, 0.8f);

    Transform Part(string partName, float diameter, float height, float bottomY, Material mat, Mesh mesh)
    {
        var go = new GameObject(partName);
        go.transform.SetParent(transform, false);
        go.transform.localPosition = new Vector3(0f, bottomY + height * 0.5f, 0f);
        go.transform.localScale = new Vector3(diameter, height, diameter); // для нашого меша height = 1, а не 2

        var mf = go.AddComponent<MeshFilter>();
        mf.sharedMesh = mesh;

        var mr = go.AddComponent<MeshRenderer>();
        if (mat != null) mr.sharedMaterial = mat;

        return go.transform;
    }

    Mesh CreateCylinderMesh(int seg)
    {
        seg = Mathf.Max(8, seg);
        float r = 0.5f;   // діаметр = 1
        float h = 0.5f;   // повна висота = 1 (від -0.5 до +0.5)

        var verts = new List<Vector3>();
        var normals = new List<Vector3>();
        var tris = new List<int>();

        // Бічна поверхня (окремі вершини для гладкого затінення)
        int sideStart = verts.Count;
        for (int i = 0; i <= seg; i++)
        {
            float angle = (float)i / seg * Mathf.PI * 2f;
            float x = Mathf.Cos(angle) * r;
            float z = Mathf.Sin(angle) * r;
            Vector3 n = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));

            verts.Add(new Vector3(x, -h, z)); normals.Add(n);
            verts.Add(new Vector3(x,  h, z)); normals.Add(n);
        }
        for (int i = 0; i < seg; i++)
        {
            int i0 = sideStart + i * 2;
            tris.Add(i0);     tris.Add(i0 + 1); tris.Add(i0 + 2);
            tris.Add(i0 + 2); tris.Add(i0 + 1); tris.Add(i0 + 3);
        }

        // Верхня кришка
        int topCenter = verts.Count;
        verts.Add(new Vector3(0f, h, 0f)); normals.Add(Vector3.up);
        int topRing = verts.Count;
        for (int i = 0; i <= seg; i++)
        {
            float angle = (float)i / seg * Mathf.PI * 2f;
            verts.Add(new Vector3(Mathf.Cos(angle) * r, h, Mathf.Sin(angle) * r));
            normals.Add(Vector3.up);
        }
        for (int i = 0; i < seg; i++)
        {
            tris.Add(topCenter);
            tris.Add(topRing + i + 1);
            tris.Add(topRing + i);
        }

        // Нижня кришка
        int botCenter = verts.Count;
        verts.Add(new Vector3(0f, -h, 0f)); normals.Add(Vector3.down);
        int botRing = verts.Count;
        for (int i = 0; i <= seg; i++)
        {
            float angle = (float)i / seg * Mathf.PI * 2f;
            verts.Add(new Vector3(Mathf.Cos(angle) * r, -h, Mathf.Sin(angle) * r));
            normals.Add(Vector3.down);
        }
        for (int i = 0; i < seg; i++)
        {
            tris.Add(botCenter);
            tris.Add(botRing + i);
            tris.Add(botRing + i + 1);
        }

        var mesh = new Mesh { name = $"SmoothCylinder_{seg}" };
        mesh.SetVertices(verts);
        mesh.SetNormals(normals);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateBounds();
        return mesh;
    }

    // УВАГА: Build видаляє всі дочірні об'єкти й створює їх заново.
    [ContextMenu("Build")]
    public void Build()
    {
        if (Application.isPlaying) return;

        for (int i = transform.childCount - 1; i >= 0; i--)
            DestroyImmediate(transform.GetChild(i).gameObject);

        Mesh cylMesh = CreateCylinderMesh(segments);

        // ступінчастий постамент: база, світле кільце, колона, капітель, світний диск зверху
        float D = pedestalDiameter, H = pedestalHeight;
        float baseH = 0.06f, ringH = 0.015f, capH = 0.05f;
        Part("Base", D * 1.4f, baseH, 0f, pedestalMaterial, cylMesh);
        Part("GlowRing", D * 1.15f, ringH, baseH, glowMaterial, cylMesh);
        Part("Column", D * 0.8f, H - baseH - ringH - capH, baseH + ringH, pedestalMaterial, cylMesh);
        Part("Cap", D * 1.15f, capH, H - capH, pedestalMaterial, cylMesh);
        Part("TopGlow", D * 0.9f, 0.012f, H, glowMaterial, cylMesh);

        // модель
        if (prefab != null)
        {
            Vector3 startPos = transform.position + Vector3.up * (H + gap + 0.5f);
            Vector3 fit;
            Transform holder = ModelUtil.SpawnCentered(prefab, transform, startPos, size, autoFit, out fit);
            holder.name = "Model";
            holder.localRotation = Quaternion.identity;
            holder.localScale = fit;

            // піднімаємо так, щоб низ моделі стояв над постаментом
            Bounds b = ModelUtil.GetBounds(holder.gameObject);
            float wantedBottom = transform.position.y + H + gap;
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