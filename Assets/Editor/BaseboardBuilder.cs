using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public static class BaseboardBuilder
{
    // ---- налаштування ----
    const float Height = 0.15f;             // висота плінтуса
    const float Depth = 0.08f;              // наскільки виступає від стіни
    const float GlowHeight = 0.02f;         // висота світної смужки зверху
    const float PassageHalfAngle = 15f;     // половина ширини проходу, градуси
    const float InnerWallInnerR = 5.3f;     // InnerWall, бік залу
    const float InnerWallOuterR = 5.7f;     // InnerWall, бік коридору
    const float OuterWallR = 10.5f;         // OuterWall

    [MenuItem("Planetarium/Build Baseboards")]
    public static void Build()
    {
        var trim = GameObject.Find("Trim");
        if (trim == null) { Debug.LogError("Об'єкт 'Trim' не знайдено в сцені"); return; }

        var bodyMat = FindMaterial("Frame_Mat");
        var glowMat = FindMaterial("Glow_Cyan");
        if (bodyMat == null || glowMat == null) { Debug.LogError("Не знайдено Frame_Mat або Glow_Cyan"); return; }

        var old = trim.transform.Find("Baseboards");
        if (old != null) Object.DestroyImmediate(old.gameObject);

        var root = new GameObject("Baseboards").transform;
        root.SetParent(trim.transform, false);

        Ring(root, "Hall", InnerWallInnerR - Depth, InnerWallInnerR, true, bodyMat, glowMat);
        Ring(root, "InnerOutside", InnerWallOuterR, InnerWallOuterR + Depth, true, bodyMat, glowMat);
        Ring(root, "Outer", OuterWallR - Depth, OuterWallR, false, bodyMat, glowMat);

        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(root.gameObject.scene);
        Debug.Log("Baseboards built");
    }

    static void Ring(Transform root, string name, float r0, float r1, bool withPassages, Material body, Material glow)
    {
        var ring = new GameObject(name).transform;
        ring.SetParent(root, false);

        if (withPassages)
        {
            for (int p = 0; p < 360; p += 90)
            {
                float a0 = p + PassageHalfAngle, a1 = p + 90f - PassageHalfAngle;
                Arc(ring, name + "_Body_" + p, r0, r1, 0f, Height, a0, a1, body);
                Arc(ring, name + "_Glow_" + p, r0, r1, Height, Height + GlowHeight, a0, a1, glow);
            }
        }
        else
        {
            Arc(ring, name + "_Body", r0, r1, 0f, Height, 0f, 360f, body);
            Arc(ring, name + "_Glow", r0, r1, Height, Height + GlowHeight, 0f, 360f, glow);
        }
    }

    static void Arc(Transform parent, string name, float r0, float r1, float y0, float y1,
                    float a0, float a1, Material mat)
    {
        var verts = new List<Vector3>();
        var tris = new List<int>();
        int steps = Mathf.Max(2, Mathf.CeilToInt((a1 - a0) / 7.5f));

        for (int i = 0; i < steps; i++)
        {
            float d0 = Mathf.Lerp(a0, a1, i / (float)steps);
            float d1 = Mathf.Lerp(a0, a1, (i + 1) / (float)steps);
            Vector3 dir = P(1f, 0f, (d0 + d1) * 0.5f);

            Quad(verts, tris, P(r1, y0, d0), P(r1, y1, d0), P(r1, y1, d1), P(r1, y0, d1), dir);      // зовнішня грань
            Quad(verts, tris, P(r0, y0, d0), P(r0, y1, d0), P(r0, y1, d1), P(r0, y0, d1), -dir);     // внутрішня грань
            Quad(verts, tris, P(r0, y1, d0), P(r1, y1, d0), P(r1, y1, d1), P(r0, y1, d1), Vector3.up); // верх
        }

        if (a1 - a0 < 359.9f)
        {
            Quad(verts, tris, P(r0, y0, a0), P(r1, y0, a0), P(r1, y1, a0), P(r0, y1, a0), -Tangent(a0)); // торець
            Quad(verts, tris, P(r0, y0, a1), P(r1, y0, a1), P(r1, y1, a1), P(r0, y1, a1), Tangent(a1));  // торець
        }

        var mesh = new Mesh { name = name };
        mesh.SetVertices(verts);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var mr = go.AddComponent<MeshRenderer>();
        mr.sharedMaterial = mat;
        mr.shadowCastingMode = ShadowCastingMode.Off;
        GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.BatchingStatic);
    }

    // кут 0 = +Z, 90 = +X (як у ExhibitRing)
    static Vector3 P(float r, float y, float deg)
    {
        float a = deg * Mathf.Deg2Rad;
        return new Vector3(Mathf.Sin(a) * r, y, Mathf.Cos(a) * r);
    }

    static Vector3 Tangent(float deg)
    {
        float a = deg * Mathf.Deg2Rad;
        return new Vector3(Mathf.Cos(a), 0f, -Mathf.Sin(a));
    }

    // сам визначає напрямок обходу, щоб грань дивилась назовні
    static void Quad(List<Vector3> v, List<int> t, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 outward)
    {
        if (Vector3.Dot(Vector3.Cross(b - a, c - a), outward) < 0f) { var s = b; b = d; d = s; }
        int i = v.Count;
        v.Add(a); v.Add(b); v.Add(c); v.Add(d);
        t.Add(i); t.Add(i + 1); t.Add(i + 2);
        t.Add(i); t.Add(i + 2); t.Add(i + 3);
    }

    static Material FindMaterial(string name)
    {
        foreach (var guid in AssetDatabase.FindAssets(name + " t:Material"))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (System.IO.Path.GetFileNameWithoutExtension(path) == name)
                return AssetDatabase.LoadAssetAtPath<Material>(path);
        }
        return null;
    }
}