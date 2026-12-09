using UnityEngine;

namespace employeeHandbook.UI
{
    /// <summary>
    /// Central place for the mod's visual identity: colors, runtime-generated textures,
    /// fonts and GUIStyles.
    ///
    /// Everything is generated in code on purpose: the mod does not need an AssetBundle,
    /// which keeps the DLL small and avoids version-specific asset references.
    /// </summary>
    internal static class ModernUI
    {
        // ---------------------------------------------------------------------
        // Palette
        // ---------------------------------------------------------------------

        // Warm amber accent, close to Lethal Company's industrial/orange look.
        public static readonly Color Accent = new Color32(255, 176, 32, 255);

        // Text colors.
        public static readonly Color TextPrimary = new Color32(242, 244, 248, 255);
        public static readonly Color TextBody = new Color32(210, 216, 228, 255);
        public static readonly Color TextMuted = new Color32(154, 163, 178, 255);
        public static readonly Color TextDark = new Color32(20, 22, 28, 255);

        // Surfaces.
        public static readonly Color PanelFill = new Color32(16, 18, 24, 244);
        public static readonly Color PanelBorder = new Color32(255, 255, 255, 22);
        public static readonly Color TipFill = new Color32(18, 20, 27, 250);
        public static readonly Color TrackOff = new Color32(52, 57, 70, 255);
        public static readonly Color KnobColor = new Color32(245, 247, 252, 255);
        public static readonly Color RowHover = new Color32(255, 255, 255, 12);
        public static readonly Color Shadow = new Color32(0, 0, 0, 110);

        // ---------------------------------------------------------------------
        // Fonts and styles
        // ---------------------------------------------------------------------

        public static Font UIFont { get; private set; }

        public static GUIStyle CardStyle { get; private set; }
        public static GUIStyle ShadowStyle { get; private set; }
        public static GUIStyle RowHoverStyle { get; private set; }
        // Invisible click target used by the custom switches and the close button.
        public static GUIStyle ClickStyle { get; private set; }
        public static GUIStyle TitleStyle { get; private set; }
        public static GUIStyle SubtitleStyle { get; private set; }
        public static GUIStyle RowTitleStyle { get; private set; }
        public static GUIStyle RowSubtitleStyle { get; private set; }
        public static GUIStyle FooterStyle { get; private set; }
        public static GUIStyle StatusStyle { get; private set; }
        public static GUIStyle StatusOnStyle { get; private set; }
        public static GUIStyle CloseButtonStyle { get; private set; }
        public static GUIStyle TipCardStyle { get; private set; }
        public static GUIStyle TipTitleStyle { get; private set; }
        public static GUIStyle TipBodyStyle { get; private set; }

        // ---------------------------------------------------------------------
        // Textures
        // ---------------------------------------------------------------------

        public static Texture2D AccentTexture { get; private set; }
        public static Texture2D ProgressTrackTexture { get; private set; }
        public static Texture2D ToggleOnTexture { get; private set; }
        public static Texture2D ToggleOffTexture { get; private set; }
        public static Texture2D KnobTexture { get; private set; }

        // 9-slice borders must be large enough to contain the rounded corner,
        // otherwise Unity stretches the corner pixels and the shape looks distorted.
        private const int PanelSliceBorder = 26;
        private const int HoverSliceBorder = 14;

        private static bool _initialized;

        // ---------------------------------------------------------------------
        // Scaling helpers
        // ---------------------------------------------------------------------

        // 1080p is our reference resolution. We keep the UI readable on smaller
        // screens and avoid it becoming tiny on 1440p / 4K displays.
        public static float Scale => Mathf.Clamp(Screen.height / 1080f, 0.8f, 1.8f);

        // ---------------------------------------------------------------------
        // Initialization
        // ---------------------------------------------------------------------

        /// <summary>
        /// Creates every texture and style once, then reuses them.
        /// Must be called from OnGUI (GUI.skin is only valid there).
        /// </summary>
        public static void EnsureInitialized()
        {
            if (_initialized)
            {
                return;
            }

            _initialized = true;

            UIFont = CreateFont();

            // Solid 1x1 textures.
            AccentTexture = CreateSolidTexture(Accent);
            ProgressTrackTexture = CreateSolidTexture(new Color32(255, 255, 255, 26));

            // Pill-shaped switch track and round knob.
            ToggleOnTexture = CreatePillTexture(104, 56, Accent);
            ToggleOffTexture = CreatePillTexture(104, 56, TrackOff);
            KnobTexture = CreateCircleTexture(48, KnobColor);

            // Rounded surfaces.
            Texture2D cardTexture = CreateRoundedPanelTexture(PanelFill, PanelBorder);
            Texture2D tipTexture = CreateRoundedPanelTexture(TipFill, PanelBorder);
            Texture2D shadowTexture = CreateRoundedPanelTexture(Shadow, Color.clear);
            Texture2D hoverTexture = CreateRoundedPanelTexture(RowHover, Color.clear, 12);

            // Accent surface used by the close button's pressed state.
            Texture2D accentPanelTexture = CreateRoundedPanelTexture(Accent, Color.clear);

            // Invisible click target. A dedicated instance avoids mutating GUIStyle.none.
            ClickStyle = new GUIStyle(GUIStyle.none);

            // Surfaces with a 9-slice border.
            CardStyle = CreatePanelStyle(cardTexture, PanelSliceBorder);
            TipCardStyle = CreatePanelStyle(tipTexture, PanelSliceBorder);
            ShadowStyle = CreatePanelStyle(shadowTexture, PanelSliceBorder);
            RowHoverStyle = CreatePanelStyle(hoverTexture, HoverSliceBorder);

            // Text styles.
            TitleStyle = CreateTextStyle(22, FontStyle.Bold, Accent, TextAnchor.MiddleLeft);
            SubtitleStyle = CreateTextStyle(13, FontStyle.Normal, TextMuted, TextAnchor.MiddleLeft);
            RowTitleStyle = CreateTextStyle(15, FontStyle.Bold, TextPrimary, TextAnchor.MiddleLeft);
            RowSubtitleStyle = CreateTextStyle(12, FontStyle.Normal, TextMuted, TextAnchor.MiddleLeft);
            FooterStyle = CreateTextStyle(11, FontStyle.Normal, TextMuted, TextAnchor.MiddleLeft);
            StatusStyle = CreateTextStyle(10, FontStyle.Bold, TextMuted, TextAnchor.MiddleCenter);
            StatusOnStyle = CreateTextStyle(10, FontStyle.Bold, Accent, TextAnchor.MiddleCenter);
            TipTitleStyle = CreateTextStyle(17, FontStyle.Bold, TextPrimary, TextAnchor.UpperLeft);
            TipBodyStyle = CreateTextStyle(13, FontStyle.Normal, TextBody, TextAnchor.UpperLeft, true);

            // Close button uses the subtle hover surface and an accent pressed state.
            CloseButtonStyle = CreateCloseButtonStyle(hoverTexture, accentPanelTexture);

            ApplyScale();
        }

        /// <summary>
        /// Updates font sizes when the game resolution changes.
        /// Calling this every OnGUI is cheap and keeps the UI readable at any resolution.
        /// </summary>
        public static void ApplyScale()
        {
            if (!_initialized)
            {
                return;
            }

            float s = Scale;

            TitleStyle.fontSize = Mathf.RoundToInt(22 * s);
            SubtitleStyle.fontSize = Mathf.RoundToInt(13 * s);
            RowTitleStyle.fontSize = Mathf.RoundToInt(15 * s);
            RowSubtitleStyle.fontSize = Mathf.RoundToInt(12 * s);
            FooterStyle.fontSize = Mathf.RoundToInt(11 * s);
            StatusStyle.fontSize = Mathf.RoundToInt(10 * s);
            StatusOnStyle.fontSize = Mathf.RoundToInt(10 * s);
            TipTitleStyle.fontSize = Mathf.RoundToInt(17 * s);
            TipBodyStyle.fontSize = Mathf.RoundToInt(13 * s);
            CloseButtonStyle.fontSize = Mathf.RoundToInt(20 * s);
        }

        // ---------------------------------------------------------------------
        // Font / style factories
        // ---------------------------------------------------------------------

        private static Font CreateFont()
        {
            try
            {
                // Prefer a modern UI font from the operating system.
                // The array makes the mod work on Windows, Linux and Steam Deck.
                Font font = UnityEngine.Font.CreateDynamicFontFromOSFont(
                    new[] { "Segoe UI", "Arial", "Liberation Sans", "DejaVu Sans" },
                    14
                );

                if (font != null)
                {
                    return font;
                }
            }
            catch
            {
                // Fall through to Unity's built-in font.
            }

            return GUI.skin.font;
        }

        private static GUIStyle CreatePanelStyle(Texture2D background, int border)
        {
            GUIStyle style = new GUIStyle(GUIStyle.none);
            style.font = UIFont;
            style.border = new RectOffset(border, border, border, border);
            style.normal.background = background;
            return style;
        }

        private static GUIStyle CreateTextStyle(
            int fontSize,
            FontStyle fontStyle,
            Color color,
            TextAnchor alignment,
            bool wordWrap = false)
        {
            GUIStyle style = new GUIStyle(GUIStyle.none);
            style.font = UIFont;
            style.fontSize = fontSize;
            style.fontStyle = fontStyle;
            style.alignment = alignment;
            style.wordWrap = wordWrap;
            style.richText = true;
            style.normal.textColor = color;
            style.hover.textColor = color;
            style.active.textColor = color;
            style.focused.textColor = color;
            return style;
        }

        private static GUIStyle CreateCloseButtonStyle(Texture2D hover, Texture2D active)
        {
            GUIStyle style = new GUIStyle(GUIStyle.none);
            style.font = UIFont;
            style.fontStyle = FontStyle.Bold;
            style.alignment = TextAnchor.MiddleCenter;
            style.border = new RectOffset(14, 14, 14, 14);
            style.normal.textColor = TextMuted;
            style.hover.background = hover;
            style.hover.textColor = TextPrimary;
            style.active.background = active;
            style.active.textColor = TextDark;
            return style;
        }

        // ---------------------------------------------------------------------
        // Texture factories
        // ---------------------------------------------------------------------

        private static Texture2D CreateSolidTexture(Color color)
        {
            Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            texture.hideFlags = HideFlags.HideAndDontSave;
            texture.SetPixel(0, 0, color);
            texture.Apply(false, true);
            return texture;
        }

        private static Texture2D CreatePillTexture(int width, int height, Color color)
        {
            Texture2D texture = CreateTexture(width, height);
            int radius = height / 2;
            Color[] pixels = new Color[width * height];

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float distance = RoundedRectDistance(
                        x + 0.5f, y + 0.5f, width, height, radius);

                    // Smooth 1px edge without an expensive supersampling loop.
                    float alpha = Mathf.Clamp01(0.5f - distance);
                    pixels[y * width + x] = new Color(
                        color.r, color.g, color.b, color.a * alpha);
                }
            }

            texture.SetPixels(pixels);
            texture.Apply(false, true);
            return texture;
        }

        private static Texture2D CreateCircleTexture(int size, Color color)
        {
            Texture2D texture = CreateTexture(size, size);
            Color[] pixels = new Color[size * size];
            float center = size * 0.5f;
            float radius = center - 1f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x + 0.5f - center;
                    float dy = y + 0.5f - center;
                    float distance = Mathf.Sqrt(dx * dx + dy * dy) - radius;
                    float alpha = Mathf.Clamp01(0.5f - distance);
                    pixels[y * size + x] = new Color(
                        color.r, color.g, color.b, color.a * alpha);
                }
            }

            texture.SetPixels(pixels);
            texture.Apply(false, true);
            return texture;
        }

        /// <summary>
        /// Creates a rounded rectangle with an optional border.
        /// The texture is meant to be used as a 9-sliced GUIStyle background.
        /// </summary>
        private static Texture2D CreateRoundedPanelTexture(
            Color fill,
            Color border,
            int radius = 24)
        {
            const int size = 96;
            const int borderWidth = 1;
            Texture2D texture = CreateTexture(size, size);
            Color[] pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float outerDistance = RoundedRectDistance(
                        x + 0.5f, y + 0.5f, size, size, radius);
                    // Offset the inner rectangle by the border width so it stays centered
                    // inside the outer shape. Without the offset the ring is 1px lopsided.
                    float innerDistance = RoundedRectDistance(
                        x + 0.5f - borderWidth, y + 0.5f - borderWidth,
                        size - borderWidth * 2, size - borderWidth * 2,
                        Mathf.Max(0, radius - borderWidth));

                    float outerAlpha = Mathf.Clamp01(0.5f - outerDistance);
                    float innerAlpha = Mathf.Clamp01(0.5f - innerDistance);

                    // Inner fill is drawn over the border ring.
                    Color borderColor = border;
                    borderColor.a *= outerAlpha;

                    Color fillColor = fill;
                    fillColor.a *= innerAlpha;

                    pixels[y * size + x] = Blend(borderColor, fillColor);
                }
            }

            texture.SetPixels(pixels);
            texture.Apply(false, true);
            return texture;
        }

        private static Texture2D CreateTexture(int width, int height)
        {
            Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.hideFlags = HideFlags.HideAndDontSave;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = FilterMode.Bilinear;
            return texture;
        }

        /// <summary>
        /// Signed distance to a rounded rectangle centered in a width x height box.
        /// Negative values are inside the shape, positive values are outside.
        /// </summary>
        private static float RoundedRectDistance(
            float px,
            float py,
            float width,
            float height,
            float radius)
        {
            float qx = Mathf.Abs(px - width * 0.5f) - (width * 0.5f - radius);
            float qy = Mathf.Abs(py - height * 0.5f) - (height * 0.5f - radius);

            float outsideX = Mathf.Max(qx, 0f);
            float outsideY = Mathf.Max(qy, 0f);

            return Mathf.Min(Mathf.Max(qx, qy), 0f)
                 + Mathf.Sqrt(outsideX * outsideX + outsideY * outsideY)
                 - radius;
        }

        /// <summary>
        /// Standard "over" alpha blending used when compositing the fill over the border.
        /// </summary>
        private static Color Blend(Color under, Color over)
        {
            float alpha = over.a + under.a * (1f - over.a);
            if (alpha <= 0.0001f)
            {
                return Color.clear;
            }

            float inverse = 1f / alpha;
            return new Color(
                (over.r * over.a + under.r * under.a * (1f - over.a)) * inverse,
                (over.g * over.a + under.g * under.a * (1f - over.a)) * inverse,
                (over.b * over.a + under.b * under.a * (1f - over.a)) * inverse,
                alpha);
        }
    }
}
