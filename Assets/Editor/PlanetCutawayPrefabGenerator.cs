#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public class PlanetCutawayPrefabGenerator : EditorWindow
{
    private struct LayerInfo
    {
        public string layerName;
        public float outerRadius;
        public Color color;
        public bool emissive;

        public LayerInfo(string name, float radius, Color col, bool emit = false)
        {
            layerName = name;
            outerRadius = radius;
            color = col;
            emissive = emit;
        }
    }

    [MenuItem("Tools/Gravity Shift/Generate 9 Prefab Irisan 3D Planet")]
    public static void GenerateAllPlanetPrefabs()
    {
        string rootFolder = "Assets/Prefabs/Lapisan3D";
        string meshFolder = rootFolder + "/MeshesAndMaterials";

        EnsureFolder("Assets/Prefabs");
        EnsureFolder(rootFolder);
        EnsureFolder(meshFolder);

        var bodies = new Dictionary<string, List<LayerInfo>>
        {
            ["Matahari"] = new List<LayerInfo>
            {
                new LayerInfo("Inti_Fusi_Nuklir", 0.28f, new Color(1.00f, 0.96f, 0.72f), true),
                new LayerInfo("Zona_Radiatif",    0.54f, new Color(1.00f, 0.72f, 0.12f), true),
                new LayerInfo("Zona_Konvektif",   0.80f, new Color(0.98f, 0.36f, 0.04f), false),
                new LayerInfo("Fotosfer",         1.00f, new Color(1.00f, 0.55f, 0.08f), false)
            },
            ["Merkurius"] = new List<LayerInfo>
            {
                new LayerInfo("Inti_Besi_Besar",  0.65f, new Color(1.00f, 0.78f, 0.25f), true),
                new LayerInfo("Mantel_Silikat",   0.88f, new Color(0.72f, 0.32f, 0.14f), false),
                new LayerInfo("Kerak_Berkawah",   1.00f, new Color(0.58f, 0.58f, 0.62f), false)
            },
            ["Venus"] = new List<LayerInfo>
            {
                new LayerInfo("Inti_Dalam",       0.32f, new Color(1.00f, 0.85f, 0.35f), true),
                new LayerInfo("Inti_Luar",        0.55f, new Color(0.96f, 0.52f, 0.10f), false),
                new LayerInfo("Mantel",           0.88f, new Color(0.84f, 0.28f, 0.08f), false),
                new LayerInfo("Kerak_Atmosfer",   1.00f, new Color(0.90f, 0.70f, 0.32f), false)
            },
            ["Bumi"] = new List<LayerInfo>
            {
                new LayerInfo("Inti_Dalam_Padat", 0.25f, new Color(1.00f, 0.92f, 0.45f), true),
                new LayerInfo("Inti_Luar_Cair",   0.50f, new Color(1.00f, 0.55f, 0.08f), false),
                new LayerInfo("Mantel",           0.88f, new Color(0.86f, 0.26f, 0.08f), false),
                new LayerInfo("Kerak_Bumi",       1.00f, new Color(0.20f, 0.55f, 0.92f), false)
            },
            ["Mars"] = new List<LayerInfo>
            {
                new LayerInfo("Inti_Besi_Nikel",  0.42f, new Color(0.98f, 0.68f, 0.22f), true),
                new LayerInfo("Mantel_Silikat",   0.86f, new Color(0.76f, 0.28f, 0.12f), false),
                new LayerInfo("Kerak_OksidaBesi", 1.00f, new Color(0.84f, 0.34f, 0.20f), false)
            },
            ["Jupiter"] = new List<LayerInfo>
            {
                new LayerInfo("Inti_Batuan_Es",   0.22f, new Color(1.00f, 0.55f, 0.20f), true),
                new LayerInfo("Hidrogen_Metalik", 0.58f, new Color(0.32f, 0.52f, 0.82f), false),
                new LayerInfo("Hidrogen_Cair",    0.84f, new Color(0.72f, 0.48f, 0.30f), false),
                new LayerInfo("Atmosfer_Gas",     1.00f, new Color(0.86f, 0.68f, 0.48f), false)
            },
            ["Saturnus"] = new List<LayerInfo>
            {
                new LayerInfo("Inti_Batuan_Es",   0.24f, new Color(1.00f, 0.60f, 0.24f), true),
                new LayerInfo("Hidrogen_Metalik", 0.52f, new Color(0.36f, 0.56f, 0.84f), false),
                new LayerInfo("Hidrogen_Cair",    0.82f, new Color(0.80f, 0.68f, 0.44f), false),
                new LayerInfo("Atmosfer_Gas",     1.00f, new Color(0.94f, 0.84f, 0.56f), false)
            },
            ["Uranus"] = new List<LayerInfo>
            {
                new LayerInfo("Inti_Silikat",     0.28f, new Color(0.95f, 0.52f, 0.22f), true),
                new LayerInfo("Mantel_Es",        0.78f, new Color(0.24f, 0.66f, 0.92f), false),
                new LayerInfo("Atmosfer_Metana",  1.00f, new Color(0.48f, 0.88f, 0.92f), false)
            },
            ["Neptunus"] = new List<LayerInfo>
            {
                new LayerInfo("Inti_Silikat",     0.28f, new Color(0.95f, 0.50f, 0.20f), true),
                new LayerInfo("Mantel_Es",        0.78f, new Color(0.18f, 0.46f, 0.90f), false),
                new LayerInfo("Atmosfer_Metana",  1.00f, new Color(0.22f, 0.38f, 0.95f), false)
            }
        };

        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
        if (urpLit == null) urpLit = Shader.Find("Standard");

        foreach (var kvp in bodies)
        {
            string bodyName = kvp.Key;
            List<LayerInfo> layers = kvp.Value;

            GameObject root = new GameObject($"{bodyName}_Struktur_3D");
            // Miringkan agar irisan terbuka menghadap kamera VR dengan jelas
            root.transform.localRotation = Quaternion.Euler(22f, -45f, -10f);

            float prevRadius = 0f;
            for (int i = 0; i < layers.Count; i++)
            {
                LayerInfo info = layers[i];
                // Sedikit selisih 0.002 agar lapisan luar tidak tumpang tindih dengan lapisan di bawahnya
                float rIn = (i == 0) ? 0f : prevRadius + 0.002f;
                float rOut = info.outerRadius;

                Mesh shellMesh = BuildCutawayShellMesh(rIn, rOut, 36, 20);
                shellMesh.name = $"{bodyName}_{info.layerName}_Mesh";
                string meshAssetPath = $"{meshFolder}/{shellMesh.name}.asset";
                AssetDatabase.CreateAsset(shellMesh, meshAssetPath);

                Material mat = new Material(urpLit);
                mat.name = $"{bodyName}_{info.layerName}_Mat";
                mat.SetColor("_BaseColor", info.color);
                mat.color = info.color;
                mat.SetFloat("_Smoothness", 0.35f);

                if (info.emissive)
                {
                    mat.EnableKeyword("_EMISSION");
                    mat.SetColor("_EmissionColor", info.color * 1.15f);
                }

                string matAssetPath = $"{meshFolder}/{mat.name}.mat";
                AssetDatabase.CreateAsset(mat, matAssetPath);

                GameObject layerObj = new GameObject(info.layerName);
                layerObj.transform.SetParent(root.transform, false);

                MeshFilter mf = layerObj.AddComponent<MeshFilter>();
                mf.sharedMesh = shellMesh;

                MeshRenderer mr = layerObj.AddComponent<MeshRenderer>();
                mr.sharedMaterial = mat;
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                mr.receiveShadows = false;

                prevRadius = rOut;
            }

            string prefabPath = $"{rootFolder}/{bodyName}_Struktur_3D.prefab";
            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            DestroyImmediate(root);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("Selesai", "9 Prefab irisan 3D planet berhasil dibuat di:\nAssets/Prefabs/Lapisan3D", "OK");
    }

    private static Mesh BuildCutawayShellMesh(float innerR, float outerR, int lonSegments, int latSegments)
    {
        List<Vector3> verts = new List<Vector3>();
        List<Vector3> norms = new List<Vector3>();
        List<int> tris = new List<int>();

        float maxPhi = Mathf.PI * 1.5f; // 270 derajat (menyisakan potongan terbuka 90 derajat)

        // 1. Permukaan luar lengkung
        int outerStart = verts.Count;
        for (int p = 0; p <= lonSegments; p++)
        {
            float phi = (p / (float)lonSegments) * maxPhi;
            float cosP = Mathf.Cos(phi);
            float sinP = Mathf.Sin(phi);

            for (int t = 0; t <= latSegments; t++)
            {
                float theta = (t / (float)latSegments) * Mathf.PI;
                float sinT = Mathf.Sin(theta);
                float cosT = Mathf.Cos(theta);

                Vector3 dir = new Vector3(sinT * cosP, cosT, sinT * sinP);
                verts.Add(dir * outerR);
                norms.Add(dir);
            }
        }

        int stride = latSegments + 1;
        for (int p = 0; p < lonSegments; p++)
        {
            for (int t = 0; t < latSegments; t++)
            {
                int i00 = outerStart + p * stride + t;
                int i10 = outerStart + (p + 1) * stride + t;
                int i11 = outerStart + (p + 1) * stride + (t + 1);
                int i01 = outerStart + p * stride + (t + 1);

                tris.Add(i00); tris.Add(i10); tris.Add(i11);
                tris.Add(i00); tris.Add(i11); tris.Add(i01);
            }
        }

        // 2. Dinding irisan datar 1 (phi = 0, menghadap -Z)
        AddCutWall(verts, norms, tris, innerR, outerR, latSegments, 0f, Vector3.back, false);

        // 3. Dinding irisan datar 2 (phi = 270 derajat, menghadap +X)
        AddCutWall(verts, norms, tris, innerR, outerR, latSegments, maxPhi, Vector3.right, true);

        Mesh mesh = new Mesh();
        mesh.SetVertices(verts);
        mesh.SetNormals(norms);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateBounds();
        return mesh;
    }

    private static void AddCutWall(List<Vector3> verts, List<Vector3> norms, List<int> tris,
        float innerR, float outerR, int latSegments, float phi, Vector3 normalDir, bool flipWinding)
    {
        float cosP = Mathf.Cos(phi);
        float sinP = Mathf.Sin(phi);
        int baseIdx = verts.Count;

        for (int t = 0; t <= latSegments; t++)
        {
            float theta = (t / (float)latSegments) * Mathf.PI;
            Vector3 dir = new Vector3(Mathf.Sin(theta) * cosP, Mathf.Cos(theta), Mathf.Sin(theta) * sinP);

            verts.Add(dir * innerR);
            norms.Add(normalDir);

            verts.Add(dir * outerR);
            norms.Add(normalDir);
        }

        for (int t = 0; t < latSegments; t++)
        {
            int a = baseIdx + t * 2;
            int b = a + 1;
            int c = baseIdx + (t + 1) * 2 + 1;
            int d = baseIdx + (t + 1) * 2;

            if (!flipWinding)
            {
                tris.Add(a); tris.Add(b); tris.Add(c);
                tris.Add(a); tris.Add(c); tris.Add(d);
            }
            else
            {
                tris.Add(a); tris.Add(c); tris.Add(b);
                tris.Add(a); tris.Add(d); tris.Add(c);
            }
        }
    }

    private static void EnsureFolder(string path)
    {
        if (!AssetDatabase.IsValidFolder(path))
        {
            string parent = Path.GetDirectoryName(path).Replace("\\", "/");
            string folderName = Path.GetFileName(path);
            AssetDatabase.CreateFolder(parent, folderName);
        }
    }
}
#endif