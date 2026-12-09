using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlanetProgressUI : MonoBehaviour
{
    [Header("Komponen UI Progres")]
    [Tooltip("Teks penghitung seperti '0/8 planet terkunci'.")]
    public TextMeshProUGUI progressCountText;

    [Tooltip("Masukkan 8 objek Image lencana berurutan dari Merkurius (0) hingga Neptunus (7).")]
    public Image[] planetBadgeImages = new Image[8];

    [Tooltip("Masukkan 8 objek TextMeshPro di dalam masing-masing lencana.")]
    public TextMeshProUGUI[] planetBadgeTexts = new TextMeshProUGUI[8];

    [Header("Warna Status Lencana")]
    public Color lockedOutColor = new Color(0.14f, 0.19f, 0.29f, 0.8f);
    public Color unlockedGlowColor = new Color(0.10f, 0.76f, 0.62f, 1f);
    public Color inactiveTextColor = new Color(0.65f, 0.72f, 0.82f, 0.85f);
    public Color activeTextColor = Color.white;

    private readonly bool[] isPlanetCompleted = new bool[8];
    private int completedCount = 0;

    void Start()
    {
        ResetProgress();
    }

    public void MarkPlanetLocked(string objectName)
    {
        int index = GetPlanetIndex(objectName);

        // Abaikan jika objek adalah Matahari (-1) atau planet ini sudah pernah terhitung (cegah hitung ganda)
        if (index < 0 || index >= 8 || isPlanetCompleted[index])
        {
            return;
        }

        isPlanetCompleted[index] = true;
        completedCount++;

        if (planetBadgeImages[index] != null)
        {
            planetBadgeImages[index].color = unlockedGlowColor;
        }

        if (planetBadgeTexts[index] != null)
        {
            planetBadgeTexts[index].color = activeTextColor;
        }

        UpdateCounterText();
    }

    private int GetPlanetIndex(string objectName)
    {
        string lower = objectName.ToLower();

        if (lower.Contains("merkurius")) return 0;
        if (lower.Contains("venus")) return 1;
        if (lower.Contains("bumi")) return 2;
        if (lower.Contains("mars")) return 3;
        if (lower.Contains("jupiter")) return 4;
        if (lower.Contains("saturnus")) return 5;
        if (lower.Contains("uranus")) return 6;
        if (lower.Contains("neptunus")) return 7;

        return -1; // Matahari tidak masuk hitungan x/8 planet
    }

    private void UpdateCounterText()
    {
        if (progressCountText != null)
        {
            progressCountText.text = $"{completedCount}/8 planet terkunci";
        }
    }

    public void ResetProgress()
    {
        completedCount = 0;

        for (int i = 0; i < 8; i++)
        {
            isPlanetCompleted[i] = false;

            if (i < planetBadgeImages.Length && planetBadgeImages[i] != null)
            {
                planetBadgeImages[i].color = lockedOutColor;
            }

            if (i < planetBadgeTexts.Length && planetBadgeTexts[i] != null)
            {
                planetBadgeTexts[i].color = inactiveTextColor;
            }
        }

        UpdateCounterText();
    }
}