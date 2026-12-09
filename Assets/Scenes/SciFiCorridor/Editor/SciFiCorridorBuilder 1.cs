#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

/// Sci-Fi Corridor builder.
/// Menu: Tools > Sci-Fi Corridor > Build Corridor
public static class SciFiCorridorBuilder
{
    // ====== PENGATURAN ======
    const int   ModuleCount = 5;      // jumlah modul koridor (tiap modul = 8 unit, memanjang ke +Z)
    const float WallStep    = 8f;     // panjang 1 modul dinding (hasil pengukuran mesh)
    const bool  AddColliders = true;  // tambahkan collider agar bisa dilewati/ditabrak
    const float DoorOpenDistance = 6f;

    // Lokasi folder dicari otomatis dari posisi skrip ini (folder Editor ada di dalam folder paket)
    static string Root
    {
        get
        {
            foreach (var g in AssetDatabase.FindAssets("SciFiCorridorBuilder t:MonoScript"))
            {
                var sp = AssetDatabase.GUIDToAssetPath(g);
                if (!sp.EndsWith("SciFiCorridorBuilder.cs")) continue;
                var editorDir = Path.GetDirectoryName(sp).Replace('\\', '/');
                return Path.GetDirectoryName(editorDir).Replace('\\', '/');
            }
            return "Assets/SciFiCorridor";
        }
    }
    static string TexRoot   { get { return Root + "/Textures"; } }
    static string MatRoot   { get { return Root + "/Materials"; } }
    static string ModelPath { get { return Root + "/Corridor.obj"; } }

    // Bagian yang diulang tiap modul (sisi kiri, lalu dicerminkan jadi sisi kanan)
    static readonly string[] SideParts = {
        "Ventana_Wall", "Pared_inferior", "Pared_superior", "Adorno_pared_superior",
        "Tubo_pared_inferior", "Tubo_pared_inferior_2", "Tubo_pared_superior",
        "Tubo_pared_superior_2", "Tubo_trasero_pared_superior", "Cylinder.006"
    };
    // Hanya di sisi kiri, modul pertama (dekorasi)
    static readonly string[] DecorLeft = { "Caja", "Coso", "Tubo_grande", "Plane.009" };

    // ====== TABEL MATERIAL (dari file .blend) ======
    class Def { public string name, folder, baseMap, normal, ms; public Color color = Color.white;
                public float metallic, smooth = 0.5f; public Color emission = Color.black; public bool plain; }
    static readonly List<Def> Defs = new List<Def>();
    static void M(string n, string f, string b, string nm, string ms) { Defs.Add(new Def { name = n, folder = f, baseMap = b, normal = nm, ms = ms }); }
    static void P(string n, float r, float g, float b, float me, float sm) { Defs.Add(new Def { name = n, plain = true, color = new Color(r, g, b), metallic = me, smooth = sm }); }
    static void E(string n, float r, float g, float b, float s) { Defs.Add(new Def { name = n, plain = true, color = Color.black, emission = new Color(r, g, b) * s }); }
    static void FillTable()
    {
        if (Defs.Count > 0) return;
        M("Detalle_pared_superior", "Paredsuperior", "Detalle pared superior_Base_Color.png", "Detalle pared superior_Normal_OpenGL.png", "Detalle pared superior_MS.png");
        M("Marco_puerta.001", "Puerta", "Marco puerta_Base_Color.png", "Marco puerta_Normal.png", "Marco puerta_MS.png");
        M("Material.001", "Tubo", "DefaultMaterial_Base_Color.png", "DefaultMaterial_Normal.png", "DefaultMaterial_MS.png");
        M("Material.002", "Pisogeneral_Piso2", "Tiles_Base_Color.png", "Tiles_Normal.png", "Tiles_MS.png");
        M("Material.003", "Pilar", "DefaultMaterial_Base_Color.png", "DefaultMaterial_Normal.png", "DefaultMaterial_MS.png");
        M("Material.004", "ParedInferior", "DefaultMaterial_Base_Color.png", "DefaultMaterial_Normal.png", "DefaultMaterial_MS.png");
        M("Material.005", "Pisogeneral", "Piso_Base_Color.png", "Piso_Normal.png", "Piso_MS.png");
        M("Material.006", "Coso", "DefaultMaterial_Base_Color.png", null, "DefaultMaterial_MS.png");
        M("Material.007", "Ventana", "DefaultMaterial_Base_Color.png", "DefaultMaterial_Normal_OpenGL.png", "DefaultMaterial_MS.png");
        M("Material.008", "Paredcerrada", "DefaultMaterial_Base_Color.png", "DefaultMaterial_Normal.png", "DefaultMaterial_MS.png");
        M("Material.009", "Paredtrasera", "DefaultMaterial_Base_Color.png", null, "DefaultMaterial_MS.png");
        M("Material.012", "Pisogeneral", "Tiles_Base_Color.png", "Tiles_Normal.png", "Tiles_MS.png");
        M("Material.017", "Caja", "DefaultMaterial_Base_Color.png", "DefaultMaterial_Normal.png", "DefaultMaterial_MS.png");
        M("Material.019", "Pisogeneral_Piso3", "Tiles_Base_Color.png", "Tiles_Normal.png", "Tiles_MS.png");
        M("Material.031", "Tubo", "DefaultMaterial_Base_Color.png", "DefaultMaterial_Normal.png", "DefaultMaterial_MS.png");
        M("Material.035", "Techo", "DefaultMaterial_Base_Color.png", "DefaultMaterial_Normal.png", "DefaultMaterial_MS.png");
        M("Pared_superior", "Paredsuperior", "Pared superior_Base_Color.png", "Pared superior_Normal_OpenGL.png", "Pared superior_MS.png");
        M("Puerta.001", "Puerta", "Puerta_Base_Color.png", "Puerta_Normal.png", "Puerta_MS.png");
        P("Material.010", 0.255f, 0.255f, 0.255f, 1f, 0.5f);
        P("Material.014", 0.255f, 0.255f, 0.255f, 1f, 0.5f);
        P("Material.015", 0f, 0f, 0f, 0f, 0.373f);
        P("Material.033", 0f, 0f, 0f, 0f, 0.373f);
        P("Material.020", 0.012f, 0.012f, 0.012f, 0f, 0.5f);
        E("Material.016", 0.221f, 0.648f, 1f, 2f);
        E("Material.032", 0.221f, 0.648f, 1f, 2f);
        E("Material.034", 1f, 1f, 1f, 1f);
    }

    // ====== MENU ======
    [MenuItem("Tools/Sci-Fi Corridor/Build Corridor")]
    public static void Build()
    {
        var mats = SetupMaterials();
        if (mats.Count == 0) return;
        var model = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
        if (model == null) { Debug.LogError("Corridor.obj tidak ditemukan di " + ModelPath); return; }

        var old = GameObject.Find("SciFi_Corridor");
        if (old != null) Undo.DestroyObjectImmediate(old);

        var tmp = (GameObject)PrefabUtility.InstantiatePrefab(model);
        Bounds wall  = BoundsOf(tmp.transform, "Pared_inferior");
        Bounds floor = BoundsOf(tmp.transform, "Piso");
        Bounds ceil  = BoundsOf(tmp.transform, "Techo");
        Bounds pil   = BoundsOf(tmp.transform, "Pilar");
        Bounds frame = BoundsOf(tmp.transform, "Door_Frame");
        float cx = ceil.center.x;                 // sumbu cermin = tengah koridor
        float total = ModuleCount * WallStep;

        var root = new GameObject("SciFi_Corridor");
        var left  = new GameObject("Left").transform;  left.SetParent(root.transform, false);
        var right = new GameObject("Right").transform; right.SetParent(root.transform, false);
        right.localPosition = new Vector3(2f * cx, 0, 0);   // cermin di sumbu X
        right.localScale    = new Vector3(-1, 1, 1);
        var mid = new GameObject("FloorCeiling").transform; mid.SetParent(root.transform, false);

        for (int i = 0; i < ModuleCount; i++)
        {
            var off = new Vector3(0, 0, i * WallStep);
            foreach (var p in SideParts) { Spawn(tmp, p, left, off, mats, true); Spawn(tmp, p, right, off, mats, true); }
            if (i == 0) foreach (var p in DecorLeft) Spawn(tmp, p, left, off, mats, true);
        }
        // Pilar di tiap sambungan modul (kiri & kanan)
        float pilarShift = wall.min.z - pil.center.z;
        for (int k = 0; k <= ModuleCount; k++)
        {
            var off = new Vector3(0, 0, pilarShift + k * WallStep);
            Spawn(tmp, "Pilar", left, off, mats, true); Spawn(tmp, "Pilar", right, off, mats, true);
        }
        // Lantai & langit-langit memakai panjangnya sendiri (lebih panjang dari 8 unit)
        for (int i = 0; i * floor.size.z < total; i++)
        { var off = new Vector3(0, 0, i * floor.size.z); Spawn(tmp, "Piso", mid, off, mats, true); Spawn(tmp, "Piso_losa", mid, off, mats, false); }
        for (int i = 0; i * ceil.size.z < total; i++)
            Spawn(tmp, "Techo", mid, new Vector3(0, 0, i * ceil.size.z), mats, true);

        // ====== PINTU (objek terpisah, bisa dibuka) ======
        var door = new GameObject("Door");
        door.transform.SetParent(root.transform, false);
        var dOff = new Vector3(0, 0, wall.min.z - frame.max.z);      // rapat ke awal dinding
        Spawn(tmp, "Door_Frame", door.transform, dOff, mats, true);
        Spawn(tmp, "Door_Lamp",  door.transform, dOff, mats, false);
        var leaf = Spawn(tmp, "Door_Leaf", door.transform, dOff, mats, false);
        if (leaf != null)
        {
            if (AddColliders) { var mc = leaf.GetComponent<MeshCollider>(); if (mc) Object.DestroyImmediate(mc); leaf.AddComponent<BoxCollider>(); }
            var sd = door.AddComponent<SlidingDoor>();
            sd.leaf = leaf.transform;
            sd.openOffset = new Vector3(0, DoorOpenDistance, 0);
        }
        var trig = door.AddComponent<BoxCollider>();                // area pemicu buka otomatis
        trig.isTrigger = true;
        trig.center = frame.center + dOff + new Vector3(0, 0, 1.5f);
        trig.size   = new Vector3(frame.size.x, frame.size.y, 6f);

        Object.DestroyImmediate(tmp);
        Selection.activeGameObject = root;
        Debug.Log("Koridor selesai dibuat: " + ModuleCount + " modul + pintu geser (tekan E / dekati dengan tag Player).");
    }

    // ====== HELPER ======
    static GameObject Spawn(GameObject template, string part, Transform parent, Vector3 offset, Dictionary<string, Material> mats, bool collider)
    {
        var src = template.transform.Find(part);
        if (src == null) { Debug.LogWarning("Bagian tidak ditemukan: " + part); return null; }
        var go = Object.Instantiate(src.gameObject, parent, false);
        go.name = part;
        go.transform.localPosition = src.localPosition + offset;
        go.transform.localRotation = src.localRotation;
        go.transform.localScale = src.localScale;
        foreach (var r in go.GetComponentsInChildren<Renderer>())
        {
            var arr = r.sharedMaterials;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == null) continue;
                string n = arr[i].name.Replace(" (Instance)", "");
                if (mats.TryGetValue(n, out var m)) arr[i] = m;
            }
            r.sharedMaterials = arr;
        }
        if (AddColliders)
        {
            var mf = go.GetComponent<MeshFilter>();
            if (mf != null && mf.sharedMesh != null && go.GetComponent<Collider>() == null)
            { var mc = go.AddComponent<MeshCollider>(); mc.sharedMesh = mf.sharedMesh; mc.enabled = collider || part == "Door_Leaf"; }
        }
        return go;
    }

    static Bounds BoundsOf(Transform root, string part)
    {
        var t = root.Find(part);
        var rs = t.GetComponentsInChildren<Renderer>();
        var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
        return b;
    }

    static Dictionary<string, Material> SetupMaterials()
    {
        FillTable();
        if (!Directory.Exists(TexRoot))
        { Debug.LogError("Folder Textures tidak ada di: " + TexRoot + ". Pastikan Corridor.obj, Textures, dan Editor berada dalam satu folder."); return new Dictionary<string, Material>(); }
        // 1) pengaturan import tekstur
        foreach (var path in Directory.GetFiles(TexRoot, "*.png", SearchOption.AllDirectories))
        {
            var ap = path.Replace('\\', '/');
            var ti = AssetImporter.GetAtPath(ap) as TextureImporter; if (ti == null) continue;
            string fn = Path.GetFileName(ap);
            bool changed = false;
            if (fn.Contains("Normal") && ti.textureType != TextureImporterType.NormalMap) { ti.textureType = TextureImporterType.NormalMap; changed = true; }
            else if (fn.EndsWith("_MS.png") && ti.sRGBTexture) { ti.sRGBTexture = false; changed = true; }
            if (ti.maxTextureSize != 2048) { ti.maxTextureSize = 2048; changed = true; }
            if (changed) ti.SaveAndReimport();
        }
        // 2) buat material
        if (!AssetDatabase.IsValidFolder(MatRoot)) AssetDatabase.CreateFolder(Root, "Materials");
        Shader sh = Shader.Find("Universal Render Pipeline/Lit"); bool urp = sh != null;
        if (!urp) sh = Shader.Find("Standard");
        var result = new Dictionary<string, Material>();
        foreach (var d in Defs)
        {
            string mp = MatRoot + "/" + d.name + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(mp);
            if (m == null) { m = new Material(sh); AssetDatabase.CreateAsset(m, mp); }
            m.shader = sh; m.name = d.name;
            string baseProp = urp ? "_BaseMap" : "_MainTex", colProp = urp ? "_BaseColor" : "_Color";
            m.SetColor(colProp, d.color);
            if (!d.plain)
            {
                SetTex(m, baseProp, d.folder, d.baseMap);
                var nt = SetTex(m, "_BumpMap", d.folder, d.normal); if (nt) m.EnableKeyword("_NORMALMAP");
                var mt = SetTex(m, "_MetallicGlossMap", d.folder, d.ms);
                if (mt) { m.EnableKeyword("_METALLICSPECGLOSSMAP"); m.SetFloat("_Metallic", 1f);
                          m.SetFloat(urp ? "_Smoothness" : "_GlossMapScale", 1f); if (urp) m.SetFloat("_SmoothnessTextureChannel", 0); }
            }
            else
            {
                m.SetFloat("_Metallic", d.metallic);
                m.SetFloat(urp ? "_Smoothness" : "_Glossiness", d.smooth);
                if (d.emission.maxColorComponent > 0)
                { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", d.emission);
                  m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive; }
            }
            EditorUtility.SetDirty(m);
            result[d.name] = m;
        }
        AssetDatabase.SaveAssets();
        return result;
    }

    static Texture2D SetTex(Material m, string prop, string folder, string file)
    {
        if (string.IsNullOrEmpty(file) || !m.HasProperty(prop)) return null;
        var t = AssetDatabase.LoadAssetAtPath<Texture2D>(TexRoot + "/" + folder + "/" + file);
        m.SetTexture(prop, t); return t;
    }
}
#endif
