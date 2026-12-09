using System.Collections.Generic;
using UnityEngine;

public class PlanetOrbitLineManager : MonoBehaviour
{
    [Header("Referensi Matahari & Planet")]
    [Tooltip("Tarik objek Matahari dari Hierarchy (opsional, otomatis terdeteksi jika kosong).")]
    public Transform sunTransform;
    [Tooltip("Masukkan ke-8 objek planet (Merkurius - Neptunus). Otomatis terdeteksi jika kosong.")]
    public List<Transform> planetTransforms = new List<Transform>();

    [Header("Mode Garis Orbit")]
    [Tooltip("Jejak cahaya yang mengikuti tepat di belakang planet saat mengorbit.")]
    public bool showMovingTrail = true;
    [Tooltip("Garis lingkaran penuh lintasan orbit mengelilingi Matahari.")]
    public bool showFullOrbitRing = true;

    [Header("Pengaturan Visual Jejak (Mengikuti Planet)")]
    public Color trailColor = new Color(0.45f, 0.88f, 1f, 0.95f);
    public float trailWidth = 0.035f;
    public float trailDuration = 12f;

    [Header("Pengaturan Visual Lingkaran Orbit")]
    public Color ringColor = new Color(0.45f, 0.88f, 1f, 0.25f);
    public float ringWidth = 0.015f;
    [Range(36, 180)]
    public int ringSegments = 96;

    [Header("Material Opsional (Kosongkan untuk Material Otomatis URP)")]
    public Material customLineMaterial;

    private readonly List<TrailRenderer> planetTrails = new List<TrailRenderer>();
    private readonly List<LineRenderer> orbitRings = new List<LineRenderer>();
    private Material runtimeMaterial;
    private bool isInitialized = false;
    private bool isOrbitLinesActive = false;

    void Start()
    {
        InitializeOrbitVisuals();
        HideOrbitLines();
    }

    private void InitializeOrbitVisuals()
    {
        if (isInitialized) return;
        isInitialized = true;

        AutoDetectTargetsIfEmpty();

        runtimeMaterial = customLineMaterial != null ? customLineMaterial : CreateSafeLineMaterial();

        foreach (Transform planet in planetTransforms)
        {
            if (planet == null) continue;

            // 1. Siapkan TrailRenderer pada setiap planet (mengikuti gerakan planet)
            if (showMovingTrail)
            {
                TrailRenderer trail = planet.GetComponent<TrailRenderer>();
                if (trail == null)
                {
                    trail = planet.gameObject.AddComponent<TrailRenderer>();
                }

                ConfigureTrailRenderer(trail);
                planetTrails.Add(trail);
            }

            // 2. Siapkan objek LineRenderer untuk cincin lintasan penuh berpusat di Matahari
            if (showFullOrbitRing && sunTransform != null)
            {
                GameObject ringObj = new GameObject($"OrbitLine_{planet.name}");
                ringObj.transform.SetParent(transform, false);

                LineRenderer lr = ringObj.AddComponent<LineRenderer>();
                ConfigureLineRenderer(lr);
                orbitRings.Add(lr);
            }
        }
    }

    private void AutoDetectTargetsIfEmpty()
    {
        CelestialBodyController[] allBodies = FindObjectsByType<CelestialBodyController>();

        if (sunTransform == null)
        {
            foreach (CelestialBodyController body in allBodies)
            {
                if (body != null && body.gameObject.name.ToLower().Contains("matahari"))
                {
                    sunTransform = body.transform;
                    break;
                }
            }
        }

        if (planetTransforms == null || planetTransforms.Count == 0)
        {
            planetTransforms = new List<Transform>();
            foreach (CelestialBodyController body in allBodies)
            {
                if (body != null && !body.gameObject.name.ToLower().Contains("matahari"))
                {
                    planetTransforms.Add(body.transform);
                }
            }
        }
    }

    private Material CreateSafeLineMaterial()
    {
        Shader shader = Shader.Find("Sprites/Default");
        if (shader == null) shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (shader == null) shader = Shader.Find("Unlit/Color");

        Material mat = new Material(shader);
        mat.color = Color.white;
        return mat;
    }

    private void ConfigureTrailRenderer(TrailRenderer trail)
    {
        trail.material = runtimeMaterial;
        trail.time = trailDuration;
        trail.minVertexDistance = 0.02f;
        trail.startWidth = trailWidth;
        trail.endWidth = 0.002f;
        trail.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        trail.receiveShadows = false;
        trail.emitting = false;

        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new[]
            {
                new GradientColorKey(trailColor, 0f),
                new GradientColorKey(trailColor, 1f)
            },
            new[]
            {
                new GradientAlphaKey(trailColor.a, 0f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        trail.colorGradient = gradient;
    }

    private void ConfigureLineRenderer(LineRenderer lr)
    {
        lr.material = runtimeMaterial;
        lr.useWorldSpace = true;
        lr.loop = true;
        lr.positionCount = ringSegments;
        lr.startWidth = ringWidth;
        lr.endWidth = ringWidth;
        lr.startColor = ringColor;
        lr.endColor = ringColor;
        lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        lr.receiveShadows = false;
        lr.gameObject.SetActive(false);
    }

    // Dipanggil otomatis saat seluruh (8/8) planet sudah terkunci dan mulai mengorbit
    public void ActivateOrbitLines()
    {
        InitializeOrbitVisuals();
        isOrbitLinesActive = true;

        // Nyalakan jejak cahaya mengikuti tiap planet
        foreach (TrailRenderer trail in planetTrails)
        {
            if (trail != null)
            {
                trail.Clear();
                trail.emitting = true;
            }
        }

        // Gambar dan nyalakan lingkaran orbit sesuai radius posisi tiap planet terhadap Matahari
        if (showFullOrbitRing && sunTransform != null)
        {
            int ringIndex = 0;
            foreach (Transform planet in planetTransforms)
            {
                if (planet == null || ringIndex >= orbitRings.Count) continue;

                LineRenderer lr = orbitRings[ringIndex];
                if (lr != null)
                {
                    UpdateRingPositions(lr, planet.position);
                    lr.gameObject.SetActive(true);
                }
                ringIndex++;
            }
        }
    }

    // Menyembunyikan garis orbit saat awal game atau saat sesi di-reset
    public void HideOrbitLines()
    {
        isOrbitLinesActive = false;

        foreach (TrailRenderer trail in planetTrails)
        {
            if (trail != null)
            {
                trail.emitting = false;
                trail.Clear();
            }
        }

        foreach (LineRenderer lr in orbitRings)
        {
            if (lr != null)
            {
                lr.gameObject.SetActive(false);
            }
        }
    }

    private void UpdateRingPositions(LineRenderer lr, Vector3 currentPlanetPos)
    {
        Vector3 sunPos = sunTransform.position;
        Vector3 upAxis = Vector3.up;
        Vector3 offset = currentPlanetPos - sunPos;

        Vector3 radial = Vector3.ProjectOnPlane(offset, upAxis);
        Vector3 planeCenter = sunPos + Vector3.Project(offset, upAxis);

        float angleStep = 360f / ringSegments;
        for (int i = 0; i < ringSegments; i++)
        {
            Quaternion rot = Quaternion.AngleAxis(angleStep * i, upAxis);
            Vector3 point = planeCenter + (rot * radial);
            lr.SetPosition(i, point);
        }
    }
}