using UnityEditor;
using UnityEngine;

public static class PlanetFactory
{
    const string PrefabDir = "Assets/Prefabs/Holograms";
    const string MatDir = "Assets/Materials";

    static readonly (string name, string[] textures)[] Planets =
    {
        ("Mercury", new[] { "2k_mercury" }),
        ("Venus",   new[] { "2k_venus_atmosphere", "2k_venus_surface" }),
        ("Moon",    new[] { "2k_moon" }),
        ("Mars",    new[] { "2k_mars" }),
        ("Jupiter", new[] { "2k_jupiter" }),
        ("Uranus",  new[] { "2k_uranus" }),
        ("Neptune", new[] { "2k_neptune" }),
    };

    [MenuItem("Planetarium/Create Planet Prefabs")]
    public static void CreateAll()
    {
        EnsureFolder("Assets", "Prefabs");
        EnsureFolder("Assets/Prefabs", "Holograms");
        EnsureFolder("Assets", "Materials");

        foreach (var p in Planets)
        {
            string prefabPath = PrefabDir + "/" + p.name + ".prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) != null)
            {
                Debug.Log("Skip (already exists): " + p.name);
                continue;
            }
            var tex = FindTexture(p.textures);
            if (tex == null)
            {
                Debug.LogWarning("Texture not found for " + p.name + " (looked for: " + string.Join(", ", p.textures) + ")");
                continue;
            }

            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = p.name;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.GetComponent<Renderer>().sharedMaterial = MakeMaterial(p.name + "_Mat", tex);
            PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
            Object.DestroyImmediate(go);
            Debug.Log("Created: " + p.name);
        }

        CreateSaturn();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    static void CreateSaturn()
    {
        string prefabPath = PrefabDir + "/Saturn.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) != null)
        {
            Debug.Log("Skip (already exists): Saturn");
            return;
        }
        var bodyTex = FindTexture(new[] { "2k_saturn" });
        var ringTex = FindTexture(new[] { "2k_saturn_ring_alpha" });
        if (bodyTex == null || ringTex == null)
        {
            Debug.LogWarning("Saturn: need textures 2k_saturn and 2k_saturn_ring_alpha");
            return;
        }

        var root = new GameObject("Saturn");
        var tilt = new GameObject("Tilt");
        tilt.transform.SetParent(root.transform, false);
        tilt.transform.localRotation = Quaternion.Euler(0f, 0f, 26.7f);

        var body = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        body.name = "Body";
        Object.DestroyImmediate(body.GetComponent<Collider>());
        body.transform.SetParent(tilt.transform, false);
        body.GetComponent<Renderer>().sharedMaterial = MakeMaterial("Saturn_Mat", bodyTex);

        var ring = new GameObject("Ring");
        ring.transform.SetParent(tilt.transform, false);
        var mesh = BuildRing(0.62f, 1.14f, 128);
        mesh.name = "SaturnRing";
        AssetDatabase.CreateAsset(mesh, PrefabDir + "/SaturnRing.asset");
        ring.AddComponent<MeshFilter>().sharedMesh = mesh;
        ring.AddComponent<MeshRenderer>().sharedMaterial = MakeRingMaterial(ringTex);

        PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        Object.DestroyImmediate(root);
        Debug.Log("Created: Saturn");
    }

    static Mesh BuildRing(float inner, float outer, int segments)
    {
        var verts = new Vector3[(segments + 1) * 2];
        var uvs = new Vector2[verts.Length];
        var tris = new int[segments * 6];
        for (int i = 0; i <= segments; i++)
        {
            float a = i / (float)segments * Mathf.PI * 2f;
            float c = Mathf.Cos(a), s = Mathf.Sin(a);
            verts[i * 2] = new Vector3(c * inner, 0f, s * inner);
            verts[i * 2 + 1] = new Vector3(c * outer, 0f, s * outer);
            uvs[i * 2] = new Vector2(0f, i / (float)segments);
            uvs[i * 2 + 1] = new Vector2(1f, i / (float)segments);
        }
        for (int i = 0; i < segments; i++)
        {
            int v = i * 2, t = i * 6;
            tris[t] = v; tris[t + 1] = v + 1; tris[t + 2] = v + 2;
            tris[t + 3] = v + 1; tris[t + 4] = v + 3; tris[t + 5] = v + 2;
        }
        var mesh = new Mesh { vertices = verts, uv = uvs, triangles = tris };
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    static Material MakeMaterial(string name, Texture2D tex)
    {
        string path = MatDir + "/" + name + ".mat";
        var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null) return existing;

        var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        mat.SetTexture("_BaseMap", tex);
        mat.SetFloat("_Smoothness", 0f);
        AssetDatabase.CreateAsset(mat, path);
        return mat;
    }

    static Material MakeRingMaterial(Texture2D tex)
    {
        string path = MatDir + "/SaturnRing_Mat.mat";
        var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null) return existing;

        var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        mat.SetTexture("_BaseMap", tex);
        mat.SetFloat("_Smoothness", 0f);
        mat.SetFloat("_Cull", 0f);              // видно з обох боків
        mat.SetFloat("_AlphaClip", 1f);         // прозорість через відсікання
        mat.SetFloat("_Cutoff", 0.3f);
        mat.EnableKeyword("_ALPHATEST_ON");
        mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.AlphaTest;
        AssetDatabase.CreateAsset(mat, path);
        return mat;
    }

    static Texture2D FindTexture(string[] names)
    {
        foreach (var name in names)
        {
            foreach (var guid in AssetDatabase.FindAssets(name + " t:Texture2D"))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (System.IO.Path.GetFileNameWithoutExtension(path) == name)
                    return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            }
        }
        return null;
    }

    static void EnsureFolder(string parent, string name)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + name))
            AssetDatabase.CreateFolder(parent, name);
    }
}