using System.Collections;
using UnityEngine;
using TMPro;

public class HologramUIManager : MonoBehaviour
{
    [Header("Referensi UI Text")]
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI statsText;
    public TextMeshProUGUI descriptionText;

    [Header("Pengaturan Posisi UI VR")]
    public float distanceFromCamera = 1.2f; // Jarak UI dari wajah (diperdekat jadi 1.2 meter)
    public float heightOffset = -0.2f;      // Sedikit lebih rendah dari sejajar mata agar tidak menutupi pandangan
    public float followSpeed = 5f;          // Kecepatan UI menyusul gerakan kepala pemain

    public static HologramUIManager Instance;
    private Transform mainCameraTransform;
    private PlanetLayer3DViewer layerViewer;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        layerViewer = GetComponent<PlanetLayer3DViewer>();
        gameObject.SetActive(false);

        if (Camera.main != null)
        {
            mainCameraTransform = Camera.main.transform;
        }
    }

    public void ShowPlanetData(CelestialBodyDefinition data)
    {
        gameObject.SetActive(true);

        // Posisikan instan di depan pemain saat baru muncul agar tidak terbang dari jauh
        if (mainCameraTransform != null)
        {
            Vector3 startPos = mainCameraTransform.position + mainCameraTransform.forward * distanceFromCamera;
            startPos.y += heightOffset;
            transform.position = startPos;
        }

        titleText.text = data.bodyName;

        statsText.text =
            $"<b>Radius:</b> {data.radius}\n" +
            $"<b>Suhu:</b> {data.temperature}\n" +
            $"<b>Periode Orbit:</b> {data.orbitalPeriod}\n" +
            $"<b>Massa:</b> {data.mass}\n" +
            $"<b>Gravitasi:</b> {data.gravity}\n" +
            $"<b>Jarak dari Matahari:</b> {data.distanceFromSun}";

        descriptionText.text = data.uniqueDescription;

        // Siapkan model irisan 3D dan teks legenda lapisannya
        if (layerViewer == null) layerViewer = GetComponent<PlanetLayer3DViewer>();
        if (layerViewer != null)
        {
            layerViewer.ShowLayersForBody(data);
        }
    }

    /// <summary>
    /// Dipanggil saat planet/Matahari berhasil masuk ke slot orbitnya:
    /// menampilkan data planet sekaligus langsung menggeser ke tab Lapisan 3D.
    /// </summary>
    public void ShowPlanetWithLayers(CelestialBodyDefinition data)
    {
        ShowPlanetData(data);
        StartCoroutine(SwitchToLayersTabNextFrame());
    }

    private IEnumerator SwitchToLayersTabNextFrame()
    {
        // Tunggu 1 frame agar HologramPageSlider siap memproses perpindahan halaman
        yield return null;

        HologramPageSlider pageSlider = GetComponent<HologramPageSlider>();
        if (pageSlider != null)
        {
            pageSlider.SwitchToPage(1);
        }
    }

    void Update()
    {
        // Mengeksekusi posisi setiap *frame* agar UI selalu mengikuti pergerakan pemain
        if (mainCameraTransform != null)
        {
            // 1. Tentukan target posisi baru di depan arah pandangan pemain
            Vector3 targetPosition = mainCameraTransform.position + mainCameraTransform.forward * distanceFromCamera;
            targetPosition.y += heightOffset;

            // 2. Gerakkan UI dengan mulus ke posisi target (Lazy Follow)
            transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * followSpeed);

            // 3. Putar UI agar permukaannya selalu menghadap lurus ke pemain
            Vector3 lookDirection = transform.position - mainCameraTransform.position;
            lookDirection.y = 0; // Memastikan UI tetap tegak, tidak menunduk/mendongak

            if (lookDirection != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * followSpeed);
            }
        }
    }

    public void ClosePanel()
    {
        if (layerViewer != null)
        {
            layerViewer.ClearCurrentLayers();
        }

        gameObject.SetActive(false); // Menyembunyikan layar hologram
    }
}