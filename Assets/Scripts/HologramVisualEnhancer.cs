using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HologramVisualEnhancer : MonoBehaviour
{
    [Header("Referensi Panel Hologram")]
    [Tooltip("Panel latar utama di dalam HologramCanvas.")]
    public RectTransform mainHologramPanel;
    [Tooltip("Masukkan kotak-kotak kartu data (Radius, Suhu, Gravitasi, dll).")]
    public RectTransform[] dataCards;
    [Tooltip("Opsional: Kotak kapsul untuk jenis planet (Body Type).")]
    public RectTransform categoryBadgePanel;
    [Tooltip("Opsional: Kotak bawah untuk Fakta Unik / Deskripsi.")]
    public RectTransform factHighlightBox;

    [Header("Palet Warna Hologram (Bisa Diubah di Inspector)")]
    public Color mainBackdropColor = new Color(0.025f, 0.055f, 0.13f, 0.90f);
    public Color cardFillColor = new Color(0.07f, 0.14f, 0.28f, 0.92f);
    public Color cyanNeonColor = new Color(0.22f, 0.78f, 0.98f, 1f);
    public Color goldAccentColor = new Color(0.98f, 0.75f, 0.15f, 1f);
    public Color bodyTextColor = new Color(0.88f, 0.93f, 0.98f, 1f);

    [Header("Dekorasi & Animasi Muncul")]
    public bool addCornerBrackets = true;
    public bool addScanline = true;
    public bool animateOnOpen = true;
    public float openAnimSpeed = 12f;

    private Sprite mainPanelSprite;
    private Sprite subCardSprite;
    private Sprite badgeSprite;
    private RectTransform scanlineRect;
    private Image scanlineImage;
    private Vector3 targetPanelScale = Vector3.one;
    private bool isInitialized = false;

    void Awake()
    {
        InitializeVisuals();
    }

    void OnEnable()
    {
        if (!isInitialized) InitializeVisuals();

        // Efek muncul membesar halus setiap kali hologram planet terbuka
        if (animateOnOpen && mainHologramPanel != null)
        {
            mainHologramPanel.localScale = targetPanelScale * 0.86f;
        }
    }

    private void InitializeVisuals()
    {
        if (isInitialized) return;
        isInitialized = true;

        mainPanelSprite = CreateRoundedSprite(128, 20f, 2.5f, mainBackdropColor, cyanNeonColor);
        subCardSprite = CreateRoundedSprite(96, 12f, 1.5f, cardFillColor, new Color(cyanNeonColor.r, cyanNeonColor.g, cyanNeonColor.b, 0.45f));
        badgeSprite = CreateRoundedSprite(64, 16f, 1.8f, new Color(0.22f, 0.17f, 0.05f, 0.95f), goldAccentColor);

        if (mainHologramPanel != null)
        {
            targetPanelScale = mainHologramPanel.localScale;
            ApplySprite(mainHologramPanel, mainPanelSprite, Color.white);

            if (addCornerBrackets) BuildCornerBrackets(mainHologramPanel);
            if (addScanline) BuildScanline(mainHologramPanel);
        }

        if (dataCards != null)
        {
            foreach (RectTransform card in dataCards)
            {
                ApplySprite(card, subCardSprite, Color.white);
            }
        }

        if (categoryBadgePanel != null)
        {
            ApplySprite(categoryBadgePanel, badgeSprite, Color.white);
            foreach (TextMeshProUGUI tmp in categoryBadgePanel.GetComponentsInChildren<TextMeshProUGUI>(true))
            {
                tmp.color = goldAccentColor;
                tmp.fontStyle |= FontStyles.Bold;
            }
        }

        if (factHighlightBox != null)
        {
            ApplySprite(factHighlightBox, subCardSprite, Color.white);
            AddLeftAccentBar(factHighlightBox, goldAccentColor);
        }

        EnhanceTextReadability();
    }

    void Update()
    {
        if (animateOnOpen && mainHologramPanel != null)
        {
            mainHologramPanel.localScale = Vector3.Lerp(mainHologramPanel.localScale, targetPanelScale, Time.unscaledDeltaTime * openAnimSpeed);
        }

        if (scanlineRect != null && mainHologramPanel != null)
        {
            float halfHeight = (mainHologramPanel.rect.height * 0.5f) - 16f;
            if (halfHeight > 10f)
            {
                float t = Mathf.Repeat(Time.unscaledTime * 0.32f, 1f);
                scanlineRect.anchoredPosition = new Vector2(0f, Mathf.Lerp(halfHeight, -halfHeight, t));

                Color c = cyanNeonColor;
                c.a = 0.18f * Mathf.Sin(t * Mathf.PI);
                scanlineImage.color = c;
            }
        }
    }

    private void ApplySprite(RectTransform target, Sprite sprite, Color tint)
    {
        if (target == null || sprite == null) return;
        Image img = target.GetComponent<Image>();
        if (img != null)
        {
            img.sprite = sprite;
            img.type = Image.Type.Sliced;
            img.color = tint;
        }
    }

    private void EnhanceTextReadability()
    {
        if (mainHologramPanel == null) return;

        foreach (TextMeshProUGUI tmp in mainHologramPanel.GetComponentsInChildren<TextMeshProUGUI>(true))
        {
            // Jangan timpa warna teks yang berada di dalam badge kategori
            if (categoryBadgePanel != null && tmp.transform.IsChildOf(categoryBadgePanel)) continue;

            if (tmp.color.r < 0.4f && tmp.color.g < 0.4f && tmp.color.b < 0.4f)
            {
                tmp.color = bodyTextColor;
            }
        }
    }

    private void AddLeftAccentBar(RectTransform parent, Color barColor)
    {
        GameObject bar = new GameObject("GoldAccentBar", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
        bar.transform.SetParent(parent, false);
        bar.GetComponent<LayoutElement>().ignoreLayout = true;

        RectTransform rt = bar.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 0.12f);
        rt.anchorMax = new Vector2(0f, 0.88f);
        rt.pivot = new Vector2(0f, 0.5f);
        rt.anchoredPosition = new Vector2(6f, 0f);
        rt.sizeDelta = new Vector2(4f, 0f);
        rt.localPosition = new Vector3(rt.localPosition.x, rt.localPosition.y, -2f);

        Image img = bar.GetComponent<Image>();
        img.color = barColor;
        img.raycastTarget = false;
    }

    private void BuildCornerBrackets(RectTransform parent)
    {
        Vector2[] anchors = { new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, 0f), new Vector2(1f, 0f) };
        for (int i = 0; i < anchors.Length; i++)
        {
            Vector2 a = anchors[i];
            float dirX = (a.x == 0f) ? 1f : -1f;
            float dirY = (a.y == 0f) ? 1f : -1f;
            CreateBracket(parent, $"HoloBracketH_{i}", a, new Vector2(dirX * 12f, dirY * 12f), new Vector2(28f, 2.5f));
            CreateBracket(parent, $"HoloBracketV_{i}", a, new Vector2(dirX * 12f, dirY * 12f), new Vector2(2.5f, 28f));
        }
    }

    private void CreateBracket(RectTransform parent, string objName, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        GameObject go = new GameObject(objName, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
        go.transform.SetParent(parent, false);
        go.GetComponent<LayoutElement>().ignoreLayout = true;

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        rt.localPosition = new Vector3(rt.localPosition.x, rt.localPosition.y, -3f);

        Image img = go.GetComponent<Image>();
        img.color = cyanNeonColor;
        img.raycastTarget = false;
    }

    private void BuildScanline(RectTransform parent)
    {
        GameObject go = new GameObject("HologramScanline", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
        go.transform.SetParent(parent, false);
        go.GetComponent<LayoutElement>().ignoreLayout = true;

        scanlineRect = go.GetComponent<RectTransform>();
        scanlineRect.anchorMin = new Vector2(0.03f, 0.5f);
        scanlineRect.anchorMax = new Vector2(0.97f, 0.5f);
        scanlineRect.sizeDelta = new Vector2(0f, 2f);
        scanlineRect.localPosition = new Vector3(0f, 0f, -2f);

        scanlineImage = go.GetComponent<Image>();
        scanlineImage.color = new Color(cyanNeonColor.r, cyanNeonColor.g, cyanNeonColor.b, 0.18f);
        scanlineImage.raycastTarget = false;
    }

    private Sprite CreateRoundedSprite(int size, float cornerRadius, float borderWidth, Color fillColor, Color borderColor)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        float half = size * 0.5f;
        float maxDist = half - cornerRadius;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = Mathf.Max(Mathf.Abs(x - half + 0.5f) - maxDist, 0f);
                float dy = Mathf.Max(Mathf.Abs(y - half + 0.5f) - maxDist, 0f);
                float dist = Mathf.Sqrt(dx * dx + dy * dy) - cornerRadius;

                if (dist > 0.5f)
                {
                    tex.SetPixel(x, y, Color.clear);
                }
                else
                {
                    float edgeAlpha = Mathf.Clamp01(0.5f - dist);
                    float borderBlend = Mathf.Clamp01(1f - Mathf.Abs(dist + borderWidth * 0.5f) / (borderWidth * 0.6f));
                    Color col = Color.Lerp(fillColor, borderColor, borderBlend * 0.85f);
                    col.a *= edgeAlpha;
                    tex.SetPixel(x, y, col);
                }
            }
        }

        tex.Apply();
        int border = Mathf.CeilToInt(cornerRadius + borderWidth + 2f);
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(border, border, border, border));
    }
}