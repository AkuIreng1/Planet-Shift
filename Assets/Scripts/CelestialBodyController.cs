using UnityEngine;

public class CelestialBodyController : MonoBehaviour
{
    [Header("Data Astronomi")]
    public CelestialBodyDefinition bodyData;

    [Header("Plakat & Slot Hologram")]
    [Tooltip("Masukkan objek NameTagCanvas milik planet ini (kosongkan untuk Matahari).")]
    public GameObject nameTagUI;
    [Tooltip("Masukkan objek Visual_Hologram dari dalam Slot planet ini.")]
    public GameObject hologramVisual;

    [Header("Status Objek")]
    public bool isLocked = false;
    public bool isGrabbed = false;
    public bool isOrbiting = false;

    [Header("Pengaturan Orbit Matahari")]
    [Tooltip("Otomatis mengisi kecepatan orbit sesuai urutan planet (Merkurius tercepat - Neptunus terlambat).")]
    public bool autoSetOrbitSpeed = true;
    [Tooltip("Kecepatan sudut mengelilingi Matahari (derajat/detik).")]
    public float orbitSpeed = 15f;
    [Tooltip("Kecepatan rotasi planet pada porosnya sendiri saat mengorbit.")]
    public float selfRotationSpeed = 20f;
    [Tooltip("Pusat orbit (otomatis mencari objek Matahari jika kosong).")]
    public Transform sunCenter;

    [Header("Pengaturan Mengambang (Zero-G)")]
    public bool enableFloating = true;
    public float floatRadius = 0.25f;
    public float floatSpeed = 0.8f;
    public float idleRotationSpeed = 12f;

    private Vector3 initialPosition;
    private Transform initialParent;
    private Transform mainCam;
    private Transform lockedSlot;
    private Vector3 currentDrift = Vector3.zero;
    private Vector3 lastControlledPosition;
    private float externalMoveGraceTimer = 0f;
    private float offsetX;
    private float offsetY;
    private float offsetZ;

    void Start()
    {
        initialPosition = transform.position;
        initialParent = transform.parent;
        lastControlledPosition = transform.position;

        if (Camera.main != null)
        {
            mainCam = Camera.main.transform;
        }

        offsetX = Random.Range(0f, 100f);
        offsetY = Random.Range(0f, 100f);
        offsetZ = Random.Range(0f, 100f);

        if (gameObject.name.ToLower().Contains("matahari") && nameTagUI != null)
        {
            nameTagUI.SetActive(false);
        }

        // Sembunyikan hologram slot di awal sampai planet di-grab
        if (hologramVisual != null)
        {
            hologramVisual.SetActive(false);
        }

        if (sunCenter == null)
        {
            GameObject sunObj = GameObject.Find("Matahari");
            if (sunObj != null) sunCenter = sunObj.transform;
        }

        if (autoSetOrbitSpeed)
        {
            AssignRealisticScaledSpeed();
        }
    }

    private void AssignRealisticScaledSpeed()
    {
        string planetName = gameObject.name.ToLower();

        if (planetName.Contains("matahari")) orbitSpeed = 0f;
        else if (planetName.Contains("merkurius")) orbitSpeed = 48f;
        else if (planetName.Contains("venus")) orbitSpeed = 35f;
        else if (planetName.Contains("bumi")) orbitSpeed = 30f;
        else if (planetName.Contains("mars")) orbitSpeed = 24f;
        else if (planetName.Contains("jupiter")) orbitSpeed = 13f;
        else if (planetName.Contains("saturnus")) orbitSpeed = 9.7f;
        else if (planetName.Contains("uranus")) orbitSpeed = 6.8f;
        else if (planetName.Contains("neptunus")) orbitSpeed = 5.4f;
    }

    void LateUpdate()
    {
        if (externalMoveGraceTimer > 0f)
        {
            externalMoveGraceTimer -= Time.deltaTime;
        }

        // Pastikan plakat langsung hilang jika planet sudah terkunci di orbit
        if (isLocked && nameTagUI != null && nameTagUI.activeSelf)
        {
            nameTagUI.SetActive(false);
        }

        // Buat plakat nama selalu menghadap kamera VR selama planet belum dipasang
        if (nameTagUI != null && nameTagUI.activeSelf && mainCam != null)
        {
            nameTagUI.transform.rotation = Quaternion.LookRotation(nameTagUI.transform.position - mainCam.position);
        }

        // FASE 1: Revolusi planet DAN slot orbitnya mengelilingi Matahari
        if (isLocked && isOrbiting)
        {
            if (hologramVisual != null && hologramVisual.activeSelf)
            {
                hologramVisual.SetActive(false);
            }

            if (sunCenter != null && orbitSpeed > 0f)
            {
                float step = orbitSpeed * Time.deltaTime;
                transform.RotateAround(sunCenter.position, Vector3.up, step);

                if (lockedSlot != null)
                {
                    lockedSlot.RotateAround(sunCenter.position, Vector3.up, step);
                }
            }

            transform.Rotate(Vector3.up, selfRotationSpeed * Time.deltaTime, Space.Self);
            return;
        }

        // Deteksi otomatis saat posisi planet digerakkan/ditarik oleh GravityTractor dari controller
        bool movedExternally = Vector3.Distance(transform.position, lastControlledPosition) > 0.0005f;
        if (movedExternally && !isLocked)
        {
            externalMoveGraceTimer = 0.25f;
        }

        bool activelyGrabbed = !isLocked && (isGrabbed || movedExternally || externalMoveGraceTimer > 0f || transform.parent != initialParent);

        // Tampilkan hologram slot HANYA saat planet sedang ditarik/dipegang dan belum terkunci
        if (hologramVisual != null && hologramVisual.activeSelf != activelyGrabbed)
        {
            hologramVisual.SetActive(activelyGrabbed);
        }

        // FASE 2: Efek mengambang sebelum planet dimasukkan ke slot
        if (!enableFloating || isLocked || activelyGrabbed)
        {
            lastControlledPosition = transform.position;
            return;
        }

        float t = Time.time * floatSpeed;

        float x = Mathf.Sin(t + offsetX) * floatRadius;
        float y = Mathf.Cos(t * 0.85f + offsetY) * floatRadius;
        float z = Mathf.Sin(t * 0.7f + offsetZ) * floatRadius;

        Vector3 targetDrift = Vector3.ClampMagnitude(new Vector3(x, y, z), floatRadius);
        Vector3 deltaMove = targetDrift - currentDrift;
        currentDrift = targetDrift;

        transform.position += deltaMove;
        lastControlledPosition = transform.position;

        transform.Rotate(Vector3.up, idleRotationSpeed * Time.deltaTime, Space.Self);
    }

    public void OnPlanetGrabbed()
    {
        if (isLocked) return;
        isGrabbed = true;
        if (hologramVisual != null) hologramVisual.SetActive(true);
    }

    public void OnPlanetReleased()
    {
        isGrabbed = false;
        externalMoveGraceTimer = 0f;
        if (hologramVisual != null) hologramVisual.SetActive(false);
    }

    public void ReturnToInitialPosition()
    {
        if (!isLocked)
        {
            isGrabbed = false;
            externalMoveGraceTimer = 0f;
            if (hologramVisual != null) hologramVisual.SetActive(false);
            currentDrift = Vector3.zero;
            transform.position = initialPosition;
            lastControlledPosition = initialPosition;
        }
    }

    public void LockToSlot(Transform slotAnchor)
    {
        if (isLocked) return;

        isLocked = true;
        isGrabbed = false;
        externalMoveGraceTimer = 0f;
        lockedSlot = slotAnchor;
        transform.position = slotAnchor.position;
        lastControlledPosition = slotAnchor.position;

        if (hologramVisual != null)
        {
            hologramVisual.SetActive(false);
        }

        if (nameTagUI != null)
        {
            nameTagUI.SetActive(false);
        }

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;

        // Perbarui HUD Progres (x/8 planet terkunci & nyalakan lencana planet)
        FindAnyObjectByType<PlanetProgressUI>()?.MarkPlanetLocked(gameObject.name);

        SunUnlockManager manager = FindAnyObjectByType<SunUnlockManager>();
        if (manager != null)
        {
            if (gameObject.name.Contains("Matahari"))
            {
                manager.UnlockAllPlanetSlots();
            }

            manager.CheckAllPlanetsLocked();
        }
    }
    public void StartOrbiting()
    {
        isOrbiting = true;
    }
}