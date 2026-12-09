using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class MainMenuVisualEnhancer : MonoBehaviour
{
    [Header("Target Panel Utama & Pop-up")]
    public RectTransform mainPanel;
    public RectTransform[] secondaryPanels;

    [Header("Palet Warna Panel & Tombol (Bisa Diubah di Inspector)")]
    public Color panelFillColor = new Color(0.03f, 0.06f, 0.14f, 0.92f);
    public Color neonAccentColor = new Color(0.22f, 0.78f, 0.98f, 1f);
    public Color primaryButtonColor = new Color(0.05f, 0.60f, 0.88f, 1f);
    public Color secondaryButtonColor = new Color(0.15f, 0.24f, 0.38f, 1f);
    public Color buttonTextColor = new Color(0.97f, 0.98f, 1f, 1f);

    [Header("Detail Dekorasi UI")]
    public bool addCornerBrackets = true;
    public bool addAnimatedScanline = true;
    public float bracketLength = 34f;
    public float bracketThickness = 3f;

    [Header("Animasi Melayang & Hover VR")]
    public bool enableFloatingMotion = true;
    public float floatAmplitude = 4f;
    public float floatSpeed = 1.4f;
    public float buttonHoverScale = 1.06f;
    public float buttonHoverZPop = -10f;

    private RectTransform scanlineRect;
    private Image scanlineImage;
    private Vector3 initialPanelPos;
    private Sprite roundedPanelSprite;
    private Sprite roundedButtonSprite;

    void Awake()
    {
        // Panel memakai dasar gelap, sedangkan tombol memakai dasar terang agar warna di Inspector tampil cerah
        roundedPanelSprite = CreateProceduralRoundedSprite(128, 22f, 2.5f, panelFillColor, neonAccentColor);
        roundedButtonSprite = CreateProceduralRoundedSprite(96, 14f, 2f, new Color(0.82f, 0.86f, 0.92f, 1f), Color.white);

        StylePanel(mainPanel);
        if (secondaryPanels != null)
        {
            foreach (RectTransform panel in secondaryPanels)
            {
                StylePanel(panel);
            }
        }

        if (mainPanel != null)
        {
            initialPanelPos = mainPanel.localPosition;

            if (addCornerBrackets)
            {
                BuildCornerBrackets(mainPanel);
            }

            if (addAnimatedScanline)
            {
                BuildScanline(mainPanel);
            }
        }

        StyleAllButtonsInMenu();
    }

    void Update()
    {
        if (enableFloatingMotion && mainPanel != null)
        {
            float offsetY = Mathf.Sin(Time.unscaledTime * floatSpeed) * floatAmplitude;
            mainPanel.localPosition = initialPanelPos + new Vector3(0f, offsetY, 0f);
        }

        if (scanlineRect != null && mainPanel != null)
        {
            float halfHeight = (mainPanel.rect.height * 0.5f) - 18f;
            if (halfHeight > 10f)
            {
                float t = Mathf.Repeat(Time.unscaledTime * 0.28f, 1f);
                float yPos = Mathf.Lerp(halfHeight, -halfHeight, t);
                scanlineRect.anchoredPosition = new Vector2(0f, yPos);

                float edgeFade = Mathf.Sin(t * Mathf.PI);
                Color c = neonAccentColor;
                c.a = 0.22f * edgeFade;
                scanlineImage.color = c;
            }
        }
    }

    private void StylePanel(RectTransform target)
    {
        if (target == null) return;

        Image img = target.GetComponent<Image>();
        if (img != null && roundedPanelSprite != null)
        {
            img.sprite = roundedPanelSprite;
            img.type = Image.Type.Sliced;
            img.color = Color.white;
        }
    }

    public void StyleAllButtonsInMenu()
    {
        Button[] buttons = GetComponentsInChildren<Button>(true);
        for (int i = 0; i < buttons.Length; i++)
        {
            Button btn = buttons[i];
            if (btn == null) continue;

            string lowerName = btn.name.ToLower();
            bool isPrimary = lowerName.Contains("mulai") || lowerName.Contains("start") || lowerName.Contains("play");
            Color baseCol = isPrimary ? primaryButtonColor : secondaryButtonColor;

            Image img = btn.GetComponent<Image>();
            if (img != null && roundedButtonSprite != null)
            {
                img.sprite = roundedButtonSprite;
                img.type = Image.Type.Sliced;
                img.color = baseCol;
            }

            // Ubah warna seluruh teks di dalam tombol menjadi putih terang & tebal
            foreach (TextMeshProUGUI tmp in btn.GetComponentsInChildren<TextMeshProUGUI>(true))
            {
                tmp.color = buttonTextColor;
                tmp.fontStyle |= FontStyles.Bold;
            }

            foreach (Text legacyText in btn.GetComponentsInChildren<Text>(true))
            {
                legacyText.color = buttonTextColor;
                legacyText.fontStyle = FontStyle.Bold;
            }

            ColorBlock cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(1.3f, 1.4f, 1.5f, 1f);
            cb.pressedColor = new Color(0.8f, 0.9f, 1f, 1f);
            cb.fadeDuration = 0.08f;
            btn.colors = cb;

            if (btn.GetComponent<VRButtonPopAnimator>() == null)
            {
                VRButtonPopAnimator anim = btn.gameObject.AddComponent<VRButtonPopAnimator>();
                anim.hoverScale = buttonHoverScale;
                anim.hoverZOffset = buttonHoverZPop;
            }
        }
    }

    private void BuildCornerBrackets(RectTransform parent)
    {
        Vector2[] anchors =
        {
            new Vector2(0f, 1f),
            new Vector2(1f, 1f),
            new Vector2(0f, 0f),
            new Vector2(1f, 0f)
        };

        for (int i = 0; i < anchors.Length; i++)
        {
            Vector2 a = anchors[i];
            float dirX = (a.x == 0f) ? 1f : -1f;
            float dirY = (a.y == 0f) ? 1f : -1f;

            CreateBracketArm(parent, $"BracketH_{i}", a, new Vector2(dirX * 14f, dirY * 14f), new Vector2(bracketLength, bracketThickness));
            CreateBracketArm(parent, $"BracketV_{i}", a, new Vector2(dirX * 14f, dirY * 14f), new Vector2(bracketThickness, bracketLength));
        }
    }

    private void CreateBracketArm(RectTransform parent, string objName, Vector2 anchor, Vector2 anchoredPos, Vector2 size)
    {
        GameObject go = new GameObject(objName, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
        go.transform.SetParent(parent, false);
        go.GetComponent<LayoutElement>().ignoreLayout = true;

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = anchor;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;
        rt.localPosition = new Vector3(rt.localPosition.x, rt.localPosition.y, -4f);

        Image img = go.GetComponent<Image>();
        img.color = neonAccentColor;
        img.raycastTarget = false;
    }

    private void BuildScanline(RectTransform parent)
    {
        GameObject go = new GameObject("HoloScanline", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
        go.transform.SetParent(parent, false);
        go.GetComponent<LayoutElement>().ignoreLayout = true;

        scanlineRect = go.GetComponent<RectTransform>();
        scanlineRect.anchorMin = new Vector2(0.04f, 0.5f);
        scanlineRect.anchorMax = new Vector2(0.96f, 0.5f);
        scanlineRect.sizeDelta = new Vector2(0f, 2.5f);
        scanlineRect.localPosition = new Vector3(0f, 0f, -2f);

        scanlineImage = go.GetComponent<Image>();
        scanlineImage.color = new Color(neonAccentColor.r, neonAccentColor.g, neonAccentColor.b, 0.2f);
        scanlineImage.raycastTarget = false;
    }

    private Sprite CreateProceduralRoundedSprite(int size, float cornerRadius, float borderWidth, Color fillColor, Color borderColor)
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

    private class VRButtonPopAnimator : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        public float hoverScale = 1.06f;
        public float hoverZOffset = -10f;

        private Vector3 baseScale;
        private Vector3 baseLocalPos;
        private Vector3 targetScale;
        private Vector3 targetLocalPos;
        private bool initialized;

        void Start()
        {
            baseScale = transform.localScale;
            baseLocalPos = transform.localPosition;
            targetScale = baseScale;
            targetLocalPos = baseLocalPos;
            initialized = true;
        }

        void Update()
        {
            if (!initialized) return;
            transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.unscaledDeltaTime * 14f);
            transform.localPosition = Vector3.Lerp(transform.localPosition, targetLocalPos, Time.unscaledDeltaTime * 14f);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            targetScale = baseScale * hoverScale;
            targetLocalPos = baseLocalPos + new Vector3(0f, 0f, hoverZOffset);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            targetScale = baseScale;
            targetLocalPos = baseLocalPos;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            targetScale = baseScale * 0.96f;
            targetLocalPos = baseLocalPos + new Vector3(0f, 0f, hoverZOffset * 0.4f);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            targetScale = baseScale * hoverScale;
            targetLocalPos = baseLocalPos + new Vector3(0f, 0f, hoverZOffset);
        }
    }
}