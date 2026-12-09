using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HologramPageSlider : MonoBehaviour
{
    [Header("Referensi Panel Halaman")]
    public RectTransform panelDataPlanet;
    public RectTransform panelLapisan3D;

    [Header("Referensi Model 3D")]
    public Transform layer3DAnchor;
    public Vector3 activeLayerScale = new Vector3(120f, 120f, 120f);

    [Header("Tombol Toggle Pojok Kiri Atas")]
    public Button togglePageButton;
    public TextMeshProUGUI toggleButtonLabel;

    [Header("Pengaturan Animasi & Warna")]
    public float slideSpeed = 14f;
    public Color dataModeButtonColor = new Color(0f, 0.75f, 1f, 1f);
    public Color layerModeButtonColor = new Color(0.12f, 0.35f, 0.65f, 1f);

    private int currentPage = 0; // 0 = Data Planet, 1 = Lapisan 3D
    private float pageWidth = 600f;
    private float lastToggleTime = -1f;

    void Awake()
    {
        SetupButtonListener();
    }

    void OnEnable()
    {
        SetupButtonListener();

        if (panelDataPlanet != null && panelDataPlanet.rect.width > 0f)
            pageWidth = panelDataPlanet.rect.width;

        SetPageImmediate(0);
    }

    private void SetupButtonListener()
    {
        if (togglePageButton == null) return;

        // Bersihkan listener runtime lama agar tidak menumpuk
        togglePageButton.onClick.RemoveListener(TogglePage);
        togglePageButton.onClick.AddListener(TogglePage);

        if (toggleButtonLabel == null)
            toggleButtonLabel = togglePageButton.GetComponentInChildren<TextMeshProUGUI>();
    }

    public void TogglePage()
    {
        // Cegah double-click dalam 0.15 detik (jika terpasang juga di Inspector OnClick)
        if (Time.unscaledTime - lastToggleTime < 0.15f) return;
        lastToggleTime = Time.unscaledTime;

        int nextPage = (currentPage == 0) ? 1 : 0;
        Debug.Log($"[HologramPageSlider] Pindah ke halaman: {(nextPage == 0 ? "Data Planet" : "Lapisan 3D")}");
        SwitchToPage(nextPage);
    }

    public void SwitchToPage(int pageIndex)
    {
        currentPage = Mathf.Clamp(pageIndex, 0, 1);

        if (panelLapisan3D != null && !panelLapisan3D.gameObject.activeSelf)
            panelLapisan3D.gameObject.SetActive(true);

        if (currentPage == 1 && layer3DAnchor != null)
            layer3DAnchor.gameObject.SetActive(true);

        UpdateButtonVisuals();
    }

    public void SetPageImmediate(int pageIndex)
    {
        currentPage = Mathf.Clamp(pageIndex, 0, 1);

        float dataTargetX = (currentPage == 0) ? 0f : -pageWidth;
        float layerTargetX = (currentPage == 0) ? pageWidth : 0f;

        if (panelDataPlanet != null)
            panelDataPlanet.anchoredPosition = new Vector2(dataTargetX, 0f);

        if (panelLapisan3D != null)
            panelLapisan3D.anchoredPosition = new Vector2(layerTargetX, 0f);

        if (layer3DAnchor != null)
        {
            layer3DAnchor.localScale = (currentPage == 1) ? activeLayerScale : Vector3.zero;
            layer3DAnchor.gameObject.SetActive(currentPage == 1);
        }

        UpdateButtonVisuals();
    }

    void Update()
    {
        float dt = Time.unscaledDeltaTime;
        float dataTargetX = (currentPage == 0) ? 0f : -pageWidth;
        float layerTargetX = (currentPage == 0) ? pageWidth : 0f;

        if (panelDataPlanet != null)
        {
            Vector2 pos = panelDataPlanet.anchoredPosition;
            pos.x = Mathf.Lerp(pos.x, dataTargetX, dt * slideSpeed);
            panelDataPlanet.anchoredPosition = pos;
        }

        if (panelLapisan3D != null)
        {
            Vector2 pos = panelLapisan3D.anchoredPosition;
            pos.x = Mathf.Lerp(pos.x, layerTargetX, dt * slideSpeed);
            panelLapisan3D.anchoredPosition = pos;
        }

        if (layer3DAnchor != null)
        {
            Vector3 targetScale = (currentPage == 1) ? activeLayerScale : Vector3.zero;
            layer3DAnchor.localScale = Vector3.Lerp(layer3DAnchor.localScale, targetScale, dt * slideSpeed);

            if (currentPage == 0 && layer3DAnchor.localScale.x < 0.05f && layer3DAnchor.gameObject.activeSelf)
                layer3DAnchor.gameObject.SetActive(false);
        }
    }

    private void UpdateButtonVisuals()
    {
        if (toggleButtonLabel != null)
            toggleButtonLabel.text = (currentPage == 0) ? "LAPISAN 3D" : "DATA PLANET";

        if (togglePageButton != null && togglePageButton.targetGraphic != null)
            togglePageButton.targetGraphic.color = (currentPage == 0) ? dataModeButtonColor : layerModeButtonColor;
    }
}