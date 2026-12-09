using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SunFirstProgressionManager : MonoBehaviour
{
    [Header("Referensi Matahari & Slot Pusatnya")]
    public Transform sunObject;
    public Transform sunTargetSlot;
    [Tooltip("Jarak sangat dekat (meter) saat Matahari sudah menempel pas di pusat slot.")]
    public float snapDetectDistance = 0.08f;

    [Header("Daftar Planet & Orbit yang Terbuka Setelah Matahari Terpasang")]
    public List<GameObject> planetsToUnlock = new List<GameObject>();
    public List<GameObject> orbitsToUnlock = new List<GameObject>();

    [Header("Efek Kemunculan")]
    public float revealDelay = 0.4f;
    public bool animatePopIn = true;
    public float popInDuration = 0.6f;
    public AudioSource unlockSfx;

    private bool sunUnlocked = false;
    private bool initializationDone = false;
    private Vector3 sunInitialPosition;
    private Dictionary<Transform, Vector3> originalPlanetScales = new Dictionary<Transform, Vector3>();

    void Awake()
    {
        foreach (GameObject planet in planetsToUnlock)
        {
            if (planet != null && !originalPlanetScales.ContainsKey(planet.transform))
            {
                originalPlanetScales.Add(planet.transform, planet.transform.localScale);
            }
        }

        SetPlanetsAndOrbitsActive(false);
    }

    IEnumerator Start()
    {
        if (sunObject != null)
        {
            sunObject.gameObject.SetActive(true);
            sunInitialPosition = sunObject.position;
        }
        if (sunTargetSlot != null)
        {
            sunTargetSlot.gameObject.SetActive(true);
        }

        // Tunggu akhir frame pertama agar jika ada skrip lain yang menyalakan planet di Start(),
        // skrip ini langsung mematikannya kembali secara paksa.
        yield return new WaitForEndOfFrame();
        SetPlanetsAndOrbitsActive(false);
        initializationDone = true;
    }

    void LateUpdate()
    {
        if (!initializationDone || sunUnlocked) return;
        if (sunObject == null || sunTargetSlot == null) return;

        // Pastikan planet tetap tersembunyi selama Matahari belum terpasang
        SetPlanetsAndOrbitsActive(false);

        // Matahari harus sudah pernah digerakkan dari posisi awalnya DAN menempel pas di slot pusat
        bool hasMovedFromStart = Vector3.Distance(sunObject.position, sunInitialPosition) > 0.05f;
        float distToSlot = Vector3.Distance(sunObject.position, sunTargetSlot.position);

        if (hasMovedFromStart && distToSlot <= snapDetectDistance)
        {
            sunUnlocked = true;
            StartCoroutine(UnlockSolarSystemRoutine());
        }
    }

    private void SetPlanetsAndOrbitsActive(bool isActive)
    {
        foreach (GameObject planet in planetsToUnlock)
        {
            if (planet != null && planet.activeSelf != isActive)
                planet.SetActive(isActive);
        }

        foreach (GameObject orbit in orbitsToUnlock)
        {
            if (orbit != null && orbit.activeSelf != isActive)
                orbit.SetActive(isActive);
        }
    }

    private IEnumerator UnlockSolarSystemRoutine()
    {
        if (revealDelay > 0f)
            yield return new WaitForSeconds(revealDelay);

        if (unlockSfx != null)
            unlockSfx.Play();

        foreach (GameObject orbit in orbitsToUnlock)
        {
            if (orbit != null) orbit.SetActive(true);
        }

        foreach (GameObject planet in planetsToUnlock)
        {
            if (planet != null)
            {
                planet.SetActive(true);
                if (animatePopIn && originalPlanetScales.ContainsKey(planet.transform))
                    planet.transform.localScale = Vector3.zero;
            }
        }

        if (animatePopIn)
        {
            float elapsed = 0f;
            while (elapsed < popInDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, elapsed / popInDuration);

                foreach (GameObject planet in planetsToUnlock)
                {
                    if (planet != null && originalPlanetScales.ContainsKey(planet.transform))
                        planet.transform.localScale = Vector3.Lerp(Vector3.zero, originalPlanetScales[planet.transform], t);
                }
                yield return null;
            }

            foreach (GameObject planet in planetsToUnlock)
            {
                if (planet != null && originalPlanetScales.ContainsKey(planet.transform))
                    planet.transform.localScale = originalPlanetScales[planet.transform];
            }
        }
    }
}