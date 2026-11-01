using UnityEngine;
using UnityEngine.UI;

public static class GameStyle
{
    // Palette: deep slate-navy surfaces, one mint-teal accent for "yours / interactive",
    // coral for the alien and danger, and warm amber / mint for the ATK / HP numbers.
    public static readonly Color Accent = new Color(0.27f, 0.95f, 0.88f);
    public static readonly Color AccentSoft = new Color(0.27f, 0.95f, 0.88f, 0.35f);
    public static readonly Color FrameLine = new Color(0.32f, 0.62f, 0.72f, 0.65f);
    public static readonly Color PanelColor = new Color(0.05f, 0.09f, 0.13f, 0.94f);
    public static readonly Color TextLight = new Color(0.88f, 0.94f, 0.97f);
    public static readonly Color TextMuted = new Color(0.56f, 0.67f, 0.75f);
    public static readonly Color Danger = new Color(1f, 0.36f, 0.4f);

    public static readonly Color BiomeFrame = new Color(1f, 0.55f, 0.22f);
    public static readonly Color CharacterFrame = new Color(0.42f, 0.55f, 1f);
    public static readonly Color SpellFrame = new Color(0.82f, 0.4f, 1f);

    public static readonly Color AttackColor = new Color(1f, 0.66f, 0.28f);
    public static readonly Color HealthColor = new Color(0.45f, 0.95f, 0.62f);
    public static readonly Color DefenseColor = new Color(0.55f, 0.78f, 1f);

    public static readonly Color PlayerCellColor = new Color(0.15f, 0.6f, 0.62f, 0.28f);
    public static readonly Color EnemyCellColor = new Color(0.62f, 0.2f, 0.26f, 0.28f);
    public static readonly Color TargetCellColor = new Color(0.27f, 0.95f, 0.88f, 0.38f);

    // Both fonts ship in TextMesh Pro's Examples & Extras Resources folder, so they load in builds too.
    private static TMPro.TMP_FontAsset uiFont;
    private static TMPro.TMP_FontAsset titleFont;

    public static TMPro.TMP_FontAsset UIFont
    {
        get
        {
            if (uiFont == null) uiFont = Resources.Load<TMPro.TMP_FontAsset>("Fonts & Materials/Oswald Bold SDF");
            return uiFont != null ? uiFont : TMPro.TMP_Settings.defaultFontAsset;
        }
    }

    public static TMPro.TMP_FontAsset TitleFont
    {
        get
        {
            if (titleFont == null) titleFont = Resources.Load<TMPro.TMP_FontAsset>("Fonts & Materials/Anton SDF");
            return titleFont != null ? titleFont : UIFont;
        }
    }

    // Oswald's "+" glyph is small next to its digits, so plus signs are drawn larger in the same font and color.
    public static string BoldPlus(string text) =>
        text.Replace("+", "<size=140%><voffset=-0.04em>+</voffset></size>");

    // ---- Procedural UI art -------------------------------------------------------------
    // Generated once at runtime so the project needs no extra texture assets.

    private static Sprite chamferSprite;
    private static Sprite chamferGradientSprite;
    private static Texture2D softDotTexture;
    private static Texture2D ringTexture;

    const int ChamferSize = 48;
    const int ChamferCut = 12;

    // Panel shape with the top-left and bottom-right corners cut diagonally, 9-sliced so it stretches.
    public static Sprite ChamferSprite => chamferSprite != null ? chamferSprite : chamferSprite = CreateChamferSprite(false);
    public static Sprite ChamferGradientSprite => chamferGradientSprite != null ? chamferGradientSprite : chamferGradientSprite = CreateChamferSprite(true);

    static Sprite CreateChamferSprite(bool gradient)
    {
        var tex = new Texture2D(ChamferSize, ChamferSize, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        for (int y = 0; y < ChamferSize; y++)
        {
            for (int x = 0; x < ChamferSize; x++)
            {
                // Signed distance (in pixels) inside the two diagonal cuts, for an anti-aliased edge.
                float topLeft = (x + (ChamferSize - 1 - y)) - ChamferCut;
                float bottomRight = ((ChamferSize - 1 - x) + y) - ChamferCut;
                float alpha = Mathf.Clamp01(Mathf.Min(topLeft, bottomRight) + 0.5f);
                float shade = gradient ? Mathf.Lerp(0.72f, 1f, y / (float)(ChamferSize - 1)) : 1f;
                tex.SetPixel(x, y, new Color(shade, shade, shade, alpha));
            }
        }
        tex.Apply();
        float border = ChamferCut + 2;
        return Sprite.Create(tex, new Rect(0, 0, ChamferSize, ChamferSize), new Vector2(0.5f, 0.5f), 100f, 0,
            SpriteMeshType.FullRect, new Vector4(border, border, border, border));
    }

    // Soft round falloff for particles and glows.
    public static Texture2D SoftDotTexture => softDotTexture != null ? softDotTexture : softDotTexture = CreateRadialTexture(r => Mathf.Pow(Mathf.Clamp01(1f - r), 2f));

    // Thin bright ring for shockwaves.
    public static Texture2D RingTexture => ringTexture != null ? ringTexture : ringTexture = CreateRadialTexture(r => Mathf.Exp(-Mathf.Pow((r - 0.8f) / 0.07f, 2f)));

    static Texture2D CreateRadialTexture(System.Func<float, float> falloff)
    {
        const int size = 64;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x + 0.5f) / size * 2f - 1f;
                float dy = (y + 0.5f) / size * 2f - 1f;
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, r >= 1f ? 0f : falloff(r)));
            }
        }
        tex.Apply();
        return tex;
    }

    public static Material CreateParticleMaterial(Texture2D texture)
    {
        Material mat = CreateFlatMaterial(Color.white);
        mat.mainTexture = texture;
        return mat;
    }

    // Turns a flat Image into a framed panel: chamfered border in the frame color with a gradient fill inset inside it.
    // The Image's current color becomes the fill color.
    public static Image StylePanel(GameObject target, float borderWidth, Color? frameColor = null)
    {
        Image root = target.GetComponent<Image>();
        if (root == null) root = target.AddComponent<Image>();
        Color fillColor = root.color;

        root.sprite = ChamferSprite;
        root.type = Image.Type.Sliced;
        root.pixelsPerUnitMultiplier = 2f;
        root.color = frameColor ?? FrameLine;

        GameObject fillObj = new GameObject("Fill");
        fillObj.transform.SetParent(target.transform, false);
        fillObj.transform.SetAsFirstSibling();
        RectTransform rt = fillObj.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(borderWidth, borderWidth);
        rt.offsetMax = new Vector2(-borderWidth, -borderWidth);

        Image fill = fillObj.AddComponent<Image>();
        fill.sprite = ChamferGradientSprite;
        fill.type = Image.Type.Sliced;
        fill.pixelsPerUnitMultiplier = 2f;
        fill.color = fillColor;
        fill.raycastTarget = false;

        // Hover/press tints should color the fill, not the frame.
        var selectable = target.GetComponent<UnityEngine.UI.Selectable>();
        if (selectable != null) selectable.targetGraphic = fill;

        return fill;
    }

    // The screen UI canvas. FindAnyObjectByType<Canvas> can return one of the small world-space
    // stat canvases on the board, which would shrink anything parented to it.
    public static Canvas MainCanvas()
    {
        foreach (var canvas in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))
        {
            if (canvas.isRootCanvas && canvas.renderMode != RenderMode.WorldSpace)
                return canvas;
        }
        return null;
    }

    public static void ApplyFont(TMPro.TMP_Text text)
    {
        if (text != null && text.font != TitleFont)
            text.font = UIFont;
    }

    public static void ApplyFontToChildren(GameObject root)
    {
        foreach (var text in root.GetComponentsInChildren<TMPro.TMP_Text>(true))
            ApplyFont(text);
    }

    // Sprites/Default is in the always-included shader list, so it renders in URP builds
    // where primitives' built-in default material shows up magenta.
    public static Material CreateFlatMaterial(Color color)
    {
        Shader shader = Shader.Find("Sprites/Default");
        if (shader == null) shader = Shader.Find("Universal Render Pipeline/Unlit");
        Material mat = new Material(shader);
        mat.color = color;
        return mat;
    }

    public static Color FrameColor(CardData data)
    {
        if (data is BiomeCard) return BiomeFrame;
        if (data is SpellCard) return SpellFrame;
        return CharacterFrame;
    }

    public static string BiomeName(BiomeType type) => type switch
    {
        BiomeType.Forest => "Green Biome",
        BiomeType.Desert => "Viscid Biome",
        BiomeType.Mountain => "Ore Biome",
        BiomeType.Swamp => "Dull Biome",
        _ => type + " Biome"
    };

    public static string ClassName(CharacterClass cls) => cls switch
    {
        CharacterClass.Barbarian => "TANK",
        CharacterClass.Archer => "ARCHER",
        CharacterClass.Assassin => "ASSASSIN",
        CharacterClass.Cavalry => "CAVALRY",
        _ => cls.ToString().ToUpper()
    };
}
