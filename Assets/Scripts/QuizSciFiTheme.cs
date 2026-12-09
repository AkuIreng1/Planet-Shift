using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuizSciFiTheme : MonoBehaviour
{
    [Header("Panel Utama Kuis")]
    public RectTransform quizMainPanel;
    public TextMeshProUGUI headerQuestionIndexText; // misal: "Pertanyaan 1/8"
    public TextMeshProUGUI questionBodyText;        // teks isi pertanyaan
    public TextMeshProUGUI feedbackText;            // opsional: teks keterangan
    public Button[] answerButtons;                  // 4 tombol pilihan jawaban

    [Header("Panel Hasil Kuis (Opsional)")]
    public RectTransform resultPanel;
    public TextMeshProUGUI resultTitleText;
    public TextMeshProUGUI resultScoreText;
    public Button[] resultButtons;                  // misal: ULANGI & KEMBALI KE MENU

    [Header("Palet Warna Hologram Sci-Fi")]
    public Color glassBgColor = new Color(0.03f, 0.08f, 0.18f, 0.92f);
    public Color neonCyan = new Color(0f, 0.85f, 1f, 1f);
    public Color softCyanGlow = new Color(0f, 0.65f, 0.95f, 0.35f);
    public Color buttonNormalColor = new Color(0.06f, 0.17f, 0.34f, 0.96f);
    public Color buttonHoverColor = new Color(0f, 0.78f, 1f, 1f);
    public Color titleCyanColor = new Color(0.45f, 0.95f, 1f, 1f);

    [Header("Animasi Scanline & Pop-In")]
    public bool enableScanline = true;
    public float scanlineSpeed = 85f;
    public float popInDuration = 0.22f;

    private RectTransform mainScanline;
    private RectTransform resultScanline;
    private Vector3 initialScale;
    private float popTimer;
    private bool isStyled = false;

    void Awake()
    {
        initialScale = transform.localScale;
        ApplyAllStyles();
    }

    void OnEnable()
    {
        if (!isStyled) ApplyAllStyles();
        popTimer = 0f;
        transform.localScale = initialScale * 0.82f;
    }

    public void ApplyAllStyles()
    {
        if (isStyled) return;

        // 1. Percantik Panel Soal Utama
        if (quizMainPanel != null)
        {
            StyleHoloPanel(quizMainPanel, "QuizMain", out mainScanline);
        }

        if (headerQuestionIndexText != null)
        {
            headerQuestionIndexText.color = titleCyanColor;
            headerQuestionIndexText.fontStyle = FontStyles.Bold | FontStyles.UpperCase;
        }

        if (questionBodyText != null)
        {
            questionBodyText.color = new Color(0.92f, 0.97f, 1f, 1f);
        }

        if (feedbackText != null)
        {
            feedbackText.color = new Color(0.65f, 0.92f, 1f, 1f);
        }

        if (answerButtons != null)
        {
            foreach (Button btn in answerButtons)
            {
                if (btn != null) StyleSciFiButton(btn);
            }
        }

        // 2. Percantik Panel Hasil Kuis (jika ada)
        if (resultPanel != null)
        {
            StyleHoloPanel(resultPanel, "QuizResult", out resultScanline);
        }

        if (resultTitleText != null)
        {
            resultTitleText.color = titleCyanColor;
            resultTitleText.fontStyle = FontStyles.Bold | FontStyles.UpperCase;
        }

        if (resultScoreText != null)
        {
            resultScoreText.color = new Color(0.90f, 0.96f, 1f, 1f);
        }

        if (resultButtons != null)
        {
            foreach (Button btn in resultButtons)
            {
                if (btn != null) StyleSciFiButton(btn);
            }
        }

        isStyled = true;
    }

    private void StyleHoloPanel(RectTransform panel, string prefix, out RectTransform scanlineOut)
    {
        scanlineOut = null;

        Image bgImg = panel.GetComponent<Image>();
        if (bgImg != null)
        {
            bgImg.sprite = null; // Hapus UISprite putih bawaan Unity
            bgImg.color = glassBgColor;
        }

        Outline outline = GetOrAddComponent<Outline>(panel.gameObject);
        outline.effectColor = neonCyan;
        outline.effectDistance = new Vector2(2f, -2f);

        Shadow glow = GetOrAddComponent<Shadow>(panel.gameObject);
        glow.effectColor = softCyanGlow;
        glow.effectDistance = new Vector2(0f, -5f);

        CreateHeaderBar(panel, prefix);
        CreateCornerBrackets(panel, prefix, 26f, 3.5f);

        if (enableScanline)
        {
            scanlineOut = CreateScanline(panel, prefix);
        }
    }

    private void CreateHeaderBar(RectTransform parentPanel, string prefix)
    {
        GameObject headerObj = new GameObject($"{prefix}_HeaderBar", typeof(RectTransform), typeof(Image));
        headerObj.transform.SetParent(parentPanel, false);
        headerObj.transform.SetAsFirstSibling();

        RectTransform rt = headerObj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(0f, 52f);

        Image img = headerObj.GetComponent<Image>();
        img.color = new Color(0f, 0.55f, 0.85f, 0.22f);
        img.raycastTarget = false;

        GameObject divider = new GameObject("HeaderDivider", typeof(RectTransform), typeof(Image));
        divider.transform.SetParent(rt, false);
        RectTransform divRt = divider.GetComponent<RectTransform>();
        divRt.anchorMin = new Vector2(0.04f, 0f);
        divRt.anchorMax = new Vector2(0.96f, 0f);
        divRt.pivot = new Vector2(0.5f, 0f);
        divRt.anchoredPosition = Vector2.zero;
        divRt.sizeDelta = new Vector2(0f, 1.5f);

        Image divImg = divider.GetComponent<Image>();
        divImg.color = new Color(0f, 0.9f, 1f, 0.65f);
        divImg.raycastTarget = false;
    }

    private void CreateCornerBrackets(RectTransform parentPanel, string prefix, float length, float thickness)
    {
        Vector2[] anchors = {
            new Vector2(0f, 1f),
            new Vector2(1f, 1f),
            new Vector2(0f, 0f),
            new Vector2(1f, 0f)
        };

        for (int i = 0; i < anchors.Length; i++)
        {
            Vector2 a = anchors[i];
            float signX = (a.x == 0f) ? 1f : -1f;
            float signY = (a.y == 0f) ? 1f : -1f;

            CreateBar(parentPanel, $"{prefix}_BracketH_{i}", a, new Vector2(signX * 4f, signY * 4f), new Vector2(length, thickness));
            CreateBar(parentPanel, $"{prefix}_BracketV_{i}", a, new Vector2(signX * 4f, signY * 4f), new Vector2(thickness, length));
        }
    }

    private void CreateBar(RectTransform parentPanel, string objName, Vector2 anchor, Vector2 offset, Vector2 size)
    {
        GameObject bar = new GameObject(objName, typeof(RectTransform), typeof(Image));
        bar.transform.SetParent(parentPanel, false);

        RectTransform rt = bar.GetComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = anchor;
        rt.anchoredPosition = offset;
        rt.sizeDelta = size;

        Image img = bar.GetComponent<Image>();
        img.color = neonCyan;
        img.raycastTarget = false;
    }

    private RectTransform CreateScanline(RectTransform parentPanel, string prefix)
    {
        GameObject scanObj = new GameObject($"{prefix}_Scanline", typeof(RectTransform), typeof(Image));
        scanObj.transform.SetParent(parentPanel, false);

        RectTransform rt = scanObj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 0.5f);
        rt.anchorMax = new Vector2(1f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(0f, 3f);

        Image img = scanObj.GetComponent<Image>();
        img.color = new Color(0f, 0.9f, 1f, 0.14f);
        img.raycastTarget = false;

        return rt;
    }

    private void StyleSciFiButton(Button btn)
    {
        Image img = btn.GetComponent<Image>();
        if (img != null)
        {
            img.sprite = null; // Otomatis hilangkan UISprite bawaan agar warna biru gelap tajam
            img.color = Color.white;
        }

        ColorBlock cb = btn.colors;
        cb.normalColor = buttonNormalColor;
        cb.highlightedColor = buttonHoverColor;
        cb.pressedColor = new Color(0.4f, 0.95f, 1f, 1f);
        cb.selectedColor = buttonHoverColor;
        cb.colorMultiplier = 1f;
        btn.colors = cb;

        Outline btnOutline = GetOrAddComponent<Outline>(btn.gameObject);
        btnOutline.effectColor = neonCyan;
        btnOutline.effectDistance = new Vector2(1.5f, -1.5f);

        TextMeshProUGUI label = btn.GetComponentInChildren<TextMeshProUGUI>();
        if (label != null)
        {
            label.color = Color.white;
            label.fontStyle = FontStyles.Bold;
        }
    }

    void Update()
    {
        if (popTimer < popInDuration)
        {
            popTimer += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(popTimer / popInDuration);
            float easeOut = 1f - Mathf.Pow(1f - t, 3f);
            transform.localScale = Vector3.Lerp(initialScale * 0.82f, initialScale, easeOut);
        }

        AnimateScanline(mainScanline, quizMainPanel);
        AnimateScanline(resultScanline, resultPanel);
    }

    private void AnimateScanline(RectTransform scanline, RectTransform panel)
    {
        if (scanline == null || panel == null || !panel.gameObject.activeInHierarchy) return;

        float halfH = panel.rect.height * 0.5f;
        if (halfH <= 0f) halfH = 200f;

        Vector2 pos = scanline.anchoredPosition;
        pos.y -= scanlineSpeed * Time.unscaledDeltaTime;
        if (pos.y < -halfH) pos.y = halfH;
        scanline.anchoredPosition = pos;
    }

    private T GetOrAddComponent<T>(GameObject target) where T : Component
    {
        T comp = target.GetComponent<T>();
        if (comp == null) comp = target.AddComponent<T>();
        return comp;
    }
}