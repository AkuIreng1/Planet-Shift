using System.Collections.Generic;
using UnityEngine;

public class SunUnlockManager : MonoBehaviour
{
    [Header("Daftar Objek Planet & Panel Progres")]
    [Tooltip("Masukkan ke-8 objek planet (Merkurius - Neptunus). Jangan masukkan Matahari.")]
    public GameObject[] planetObjects;
    [Tooltip("Masukkan objek ProgressPanel dari dalam ObjectiveHUDCanvas.")]
    public GameObject progressPanel;

    [Header("Daftar Slot Orbit Planet")]
    [Tooltip("Masukkan semua objek Slot Orbit planet (MerkuriusHolo - NeptunusHolo). Jangan masukkan slot Matahari.")]
    public GameObject[] planetOrbitSlots;

    [Header("Efek Opsional")]
    [Tooltip("Opsional: Audio saat seluruh orbit planet menyala terbuka.")]
    public AudioSource unlockSound;
    [Tooltip("Opsional: Audio saat seluruh tata surya selesai disusun dan mulai mengorbit.")]
    public AudioSource allPlanetsCompletedSound;

    private bool isSolarSystemUnlocked = false;
    private bool allPlanetsOrbiting = false;
    private List<GameObject> managedPlanets = new List<GameObject>();

    void Awake()
    {
        CachePlanetList();
    }

    void Start()
    {
        // Di Main Menu awal: biarkan seluruh planet terlihat, sembunyikan slot orbit, panel progres, & garis orbit
        SetPlanetsVisible(true);
        SetPlanetSlotsVisible(false);

        if (progressPanel != null)
        {
            progressPanel.SetActive(false);
        }

        FindAnyObjectByType<PlanetOrbitLineManager>()?.HideOrbitLines();
    }

    private void CachePlanetList()
    {
        managedPlanets.Clear();

        if (planetObjects != null && planetObjects.Length > 0)
        {
            foreach (GameObject p in planetObjects)
            {
                if (p != null && !p.name.ToLower().Contains("matahari"))
                {
                    managedPlanets.Add(p);
                }
            }
        }
        else
        {
            // Cadangan otomatis jika array planetObjects di Inspector belum diisi
            CelestialBodyController[] allBodies = FindObjectsByType<CelestialBodyController>();
            foreach (CelestialBodyController body in allBodies)
            {
                if (body != null && !body.gameObject.name.ToLower().Contains("matahari"))
                {
                    managedPlanets.Add(body.gameObject);
                }
            }
        }
    }

    // Dipanggil oleh MainMenuManager saat tombol Mulai ditekan
    public void PrepareSunMission()
    {
        isSolarSystemUnlocked = false;
        allPlanetsOrbiting = false;

        if (managedPlanets.Count == 0)
        {
            CachePlanetList();
        }

        // Sembunyikan ke-8 planet, slot orbitnya, panel progres, dan garis orbit
        SetPlanetsVisible(false);
        SetPlanetSlotsVisible(false);

        if (progressPanel != null)
        {
            progressPanel.SetActive(false);
        }

        FindAnyObjectByType<PlanetOrbitLineManager>()?.HideOrbitLines();
    }

    // Dipanggil otomatis saat Matahari berhasil ditempatkan di slot tengah
    public void UnlockAllPlanetSlots()
    {
        if (isSolarSystemUnlocked) return;
        isSolarSystemUnlocked = true;

        // Munculkan kembali ke-8 planet dan seluruh slot orbitnya
        SetPlanetsVisible(true);
        SetPlanetSlotsVisible(true);

        // Munculkan panel progres (0/8 planet terkunci)
        if (progressPanel != null)
        {
            progressPanel.SetActive(true);
            FindAnyObjectByType<PlanetProgressUI>()?.ResetProgress();
        }

        if (unlockSound != null)
        {
            unlockSound.Play();
        }

        Debug.Log("MATAHARI TERPASANG: Planet, orbit, dan panel progres kini terbuka!");
        FindAnyObjectByType<ObjectiveUIManager>()?.UpdateObjective("OBJEKTIF: Susun seluruh planet ke orbitnya.", true);
    }

    private void SetPlanetsVisible(bool visible)
    {
        foreach (GameObject planet in managedPlanets)
        {
            if (planet != null)
            {
                planet.SetActive(visible);
            }
        }
    }

    private void SetPlanetSlotsVisible(bool visible)
    {
        if (planetOrbitSlots == null) return;

        foreach (GameObject slot in planetOrbitSlots)
        {
            if (slot != null)
            {
                slot.SetActive(visible);
            }
        }
    }

    // Dipanggil setiap kali ada planet yang berhasil dikunci ke slot orbitnya
    public void CheckAllPlanetsLocked()

    {
        GravityShiftAudio.Instance?.PlayOrbitLock();

        if (allPlanetsOrbiting) return;
        if (allPlanetsOrbiting) return;

        CelestialBodyController[] allBodies = FindObjectsByType<CelestialBodyController>();
        if (allBodies.Length == 0) return;

        foreach (CelestialBodyController body in allBodies)
        {
            if (!body.isLocked) return;
        }

        allPlanetsOrbiting = true;

        foreach (CelestialBodyController body in allBodies)
        {
            body.StartOrbiting();
        }

        // Munculkan garis orbit dan jejak cahaya mengikuti seluruh planet yang mengorbit Matahari
        FindAnyObjectByType<PlanetOrbitLineManager>()?.ActivateOrbitLines();

        if (allPlanetsCompletedSound != null)
        {
            allPlanetsCompletedSound.Play();
        }

        Debug.Log("TATA SURYA LENGKAP: Seluruh planet mulai mengorbit Matahari!");
        FindAnyObjectByType<ObjectiveUIManager>()?.UpdateObjective("SELESAI: Seluruh planet kini mengorbit Matahari.", true);
        FindAnyObjectByType<PlanetQuizManager>()?.StartQuizWithDelay(4f);
    }
}