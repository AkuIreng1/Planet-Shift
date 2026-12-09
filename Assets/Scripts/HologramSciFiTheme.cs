using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HologramSciFiTheme : MonoBehaviour
{
    [Header("Referensi Utama HologramCanvas")]
    public RectTransform backgroundPanel;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI statsText;
    public TextMeshProUGUI descriptionText;
    public Button[] hologramButtons;

    [Header("Palet Warna Hologram Sci-Fi")]
    public Color glassBgColor = new Color(0.03f, 0.08f, 0.18f, 0.90f);
    public Color neonCyan = new Color(0f, 0.85f, 1f, 1f);
    public Color softCyan = new Color(0f, 0.65f, 0.95f, 0.35f);
    public Color buttonNormalColor = new Color(0.06f, 0.17f, 0.34f, 0.95f);
    public Color buttonHoverColor = new Color(0f, 0.78f, 1f, 1f);
    public Color titleGoldCyan = new Color(0.45f, 0.95f, 1f, 1f);

    [Header("Efek Animasi")]
    public bool enableScanline = true;
    public float scanlineSpeed = 90f;
    public float popInDuration = 0.22f;

    private RectTransform scanlineRect;
    private Vector3 initialScale;
    private float popTimer;
    private bool isBuilt = false;

    void Awake()
    {
        initialScale = transform.localScale;
        BuildSciFiLook();
    }

    void OnEnable()
    {
        if (!isBuilt) BuildSciFiLook();
        popTimer = 0f;
        transform.localScale = initialScale * 0.78f;
    }

    public void BuildSciFiLook()
    {
        if (isBuilt || backgroundPanel == null) return;

        // 1. Ubah latar utama menjadi kaca biru gelap + garis tepi neon & glow
        Image bgImg = backgroundPanel.GetComponent<Image>();
        if (bgImg != null)
        {
            bgImg.color = glassBgColor;
        }

        Outline mainOutline = GetOrAddComponent<Outline>(backgroundPanel.gameObject);
        mainOutline.effectColor = neonCyan;
        mainOutline.effectDistance = new Vector2(2f, -2f);

        Shadow mainGlow = GetOrAddComponent<Shadow>(backgroundPanel.gameObject);
        mainGlow.effectColor = softCyan;
        mainGlow.effectDistance = new Vector2(0f, -5f);

        // 2. Tambahkan Header Bar tipis di bagian atas panel
        CreateHeaderBar();

        // 3. Tambahkan 4 Siku Neon (Corner Brackets)
        CreateCornerBrackets(28f, 3.5f);

        // 4. Tambahkan garis Scanline berjalan
        if (enableScanline)
        {
            CreateScanline();
        }

        // 5. Percantik Tipografi Teks
        if (titleText != null)
        {
            titleText.color = titleGoldCyan;
            titleText.fontStyle = FontStyles.Bold | FontStyles.UpperCase;
        }

        if (statsText != null)
        {
            statsText.color = new Color(0.88f, 0.96f, 1f, 1f);
        }

        if (descriptionText != null)
        {
            descriptionText.color = new Color(0.75f, 0.90f, 1f, 0.95f);
        }

        // 6. Percantik semua tombol dengan border neon & efek sorot laser VR
        if (hologramButtons != null)
        {
            foreach (Button btn in hologramButtons)
            {
                if (btn == null) continue;
                StyleSciFiButton(btn);
            }
        }

        isBuilt = true;
    }

    private void CreateHeaderBar()
    {
        GameObject headerObj = new GameObject("SciFi_HeaderBar", typeof(RectTransform), typeof(Image));
        headerObj.transform.SetParent(backgroundPanel, false);
        headerObj.transform.SetAsFirstSibling();

        RectTransform rt = headerObj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(0f, 54f);

        Image img = headerObj.GetComponent<Image>();
        img.color = new Color(0f, 0.55f, 0.85f, 0.22f);
        img.raycastTarget = false;

        // Garis pemisah bawah header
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

    private void CreateCornerBrackets(float length, float thickness)
    {
        Vector2[] anchors = {
            new Vector2(0f, 1f), // Kiri Atas
            new Vector2(1f, 1f), // Kanan Atas
            new Vector2(0f, 0f), // Kiri Bawah
            new Vector2(1f, 0f)  // Kanan Bawah
        };

        for (int i = 0; i < anchors.Length; i++)
        {
            Vector2 a = anchors[i];
            float signX = (a.x == 0f) ? 1f : -1f;
            float signY = (a.y == 0f) ? 1f : -1f;

            CreateBar($"Bracket_H_{i}", a, new Vector2(signX * 4f, signY * 4f), new Vector2(length, thickness));
            CreateBar($"Bracket_V_{i}", a, new Vector2(signX * 4f, signY * 4f), new Vector2(thickness, length));
        }
    }

    private void CreateBar(string objName, Vector2 anchor, Vector2 offset, Vector2 size)
    {
        GameObject bar = new GameObject(objName, typeof(RectTransform), typeof(Image));
        bar.transform.SetParent(backgroundPanel, false);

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

    private void CreateScanline()
    {
        GameObject scanObj = new GameObject("SciFi_Scanline", typeof(RectTransform), typeof(Image));
        scanObj.transform.SetParent(backgroundPanel, false);

        scanlineRect = scanObj.GetComponent<RectTransform>();
        scanlineRect.anchorMin = new Vector2(0f, 0.5f);
        scanlineRect.anchorMax = new Vector2(1f, 0.5f);
        scanlineRect.pivot = new Vector2(0.5f, 0.5f);
        scanlineRect.sizeDelta = new Vector2(0f, 3f);

        Image img = scanObj.GetComponent<Image>();
        img.color = new Color(0f, 0.9f, 1f, 0.14f);
        img.raycastTarget = false;
    }

    private void StyleSciFiButton(Button btn)
    {
        Image img = btn.GetComponent<Image>();
        if (img != null) img.color = Color.white;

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
        // Animasi pop-in halus saat hologram muncul
        if (popTimer < popInDuration)
        {
            popTimer += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(popTimer / popInDuration);
            float easeOut = 1f - Mathf.Pow(1f - t, 3f);
            transform.localScale = Vector3.Lerp(initialScale * 0.78f, initialScale, easeOut);
        }

        // Animasi garis scanline turun naik di dalam panel
        if (scanlineRect != null && backgroundPanel != null)
        {
            float halfH = backgroundPanel.rect.height * 0.5f;
            if (halfH <= 0f) halfH = 200f;

            Vector2 pos = scanlineRect.anchoredPosition;
            pos.y -= scanlineSpeed * Time.unscaledDeltaTime;
            if (pos.y < -halfH) pos.y = halfH;
            scanlineRect.anchoredPosition = pos;
        }
    }

    private T GetOrAddComponent<T>(GameObject target) where T : Component
    {
        T comp = target.GetComponent<T>();
        if (comp == null) comp = target.AddComponent<T>();
        return comp;
    }
}