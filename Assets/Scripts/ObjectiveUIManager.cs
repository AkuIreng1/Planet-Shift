using System.Collections;
using UnityEngine;
using TMPro;

public class ObjectiveUIManager : MonoBehaviour
{
    [Header("Referensi UI")]
    public RectTransform objectivePanel;
    public TextMeshProUGUI objectiveText;

    [Tooltip("Masukkan objek HologramCanvas (atau panel data planet yang muncul/tutup).")]
    public GameObject hologramPanel;

    [Header("Pengaturan Anti-Tabrakan")]
    [Tooltip("Sembunyikan panel objektif di pojok selama panel Data Planet sedang dibuka.")]
    public bool hideWhileHologramOpen = true;

    [Header("Pengaturan Posisi & Skala")]
    public Vector2 centerPosition = Vector2.zero;
    [Tooltip("Digeser lebih tinggi ke pojok kiri atas agar di luar area panel Data Planet.")]
    public Vector2 cornerPosition = new Vector2(-260f, 185f);
    [Range(0.2f, 1f)]
    public float cornerScale = 0.45f;

    [Header("Pengaturan Waktu Animasi")]
    public float displayDuration = 3.0f;
    public float transitionDuration = 0.8f;

    private Coroutine activeAnimation;

    void Start()
    {
        if (objectivePanel != null)
        {
            PlayObjectiveIntro();
        }
    }

    void Update()
    {
        // Otomatis sembunyikan panel objektif saat panel Data Planet sedang terbuka
        if (hideWhileHologramOpen && hologramPanel != null && objectivePanel != null)
        {
            bool shouldShow = !hologramPanel.activeInHierarchy;
            if (objectivePanel.gameObject.activeSelf != shouldShow)
            {
                objectivePanel.gameObject.SetActive(shouldShow);
            }
        }
    }

    public void PlayObjectiveIntro()
    {
        if (activeAnimation != null) StopCoroutine(activeAnimation);
        activeAnimation = StartCoroutine(AnimateToCornerRoutine());
    }

    public void UpdateObjective(string newText, bool popToCenter = true)
    {
        if (objectiveText != null)
        {
            objectiveText.text = newText;
        }

        if (popToCenter)
        {
            PlayObjectiveIntro();
        }
    }

    private IEnumerator AnimateToCornerRoutine()
    {
        // Tunggu sampai pemain menekan tombol OK dan menutup panel Data Planet terlebih dahulu
        if (hologramPanel != null && hologramPanel.activeInHierarchy)
        {
            yield return new WaitUntil(() => !hologramPanel.activeInHierarchy);
            yield return new WaitForSeconds(0.2f);
        }

        objectivePanel.gameObject.SetActive(true);

        // 1. Muncul di tengah pandangan dengan ukuran penuh
        objectivePanel.anchoredPosition = centerPosition;
        objectivePanel.localScale = Vector3.one;

        // 2. Tahan beberapa detik agar terbaca
        yield return new WaitForSeconds(displayDuration);

        // 3. Animasi mengecil ke pojok kiri atas
        float elapsed = 0f;
        Vector3 startScale = Vector3.one;
        Vector3 targetScale = Vector3.one * cornerScale;

        while (elapsed < transitionDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / transitionDuration);

            objectivePanel.anchoredPosition = Vector2.Lerp(centerPosition, cornerPosition, t);
            objectivePanel.localScale = Vector3.Lerp(startScale, targetScale, t);

            yield return null;
        }

        objectivePanel.anchoredPosition = cornerPosition;
        objectivePanel.localScale = targetScale;
    }
}