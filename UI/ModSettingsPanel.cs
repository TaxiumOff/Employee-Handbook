using employeeHandbook.Configuration;
using UnityEngine;

namespace employeeHandbook.UI
{
    /// <summary>
    /// Modern in-game settings window for the handbook.
    ///
    /// It is drawn with IMGUI because the mod has no UI asset bundle and must work
    /// without LethalConfig or ConfigurationManager installed. The window only shows
    /// while the game's own settings screen is open, so it never covers gameplay.
    /// </summary>
    internal sealed class ModSettingsPanel : MonoBehaviour
    {
        // Re-checking the game hierarchy four times per second is cheap and makes the
        // panel appear quickly without running FindObjectsOfType every frame.
        private const float CheckInterval = 0.25f;

        // Design size. Every drawing coordinate below is expressed against this size
        // and then multiplied by the current UI scale.
        private const float WindowWidth = 560f;
        private const float WindowHeight = 328f;

        private enum Setting
        {
            Tips,
            EasyMode
        }

        private float _nextCheckTime;
        private float _uiScale = 1f;
        private float _panelAlpha;
        private float _tipsTransition;
        private float _easyModeTransition;
        private float _tipsPress;
        private float _easyModePress;
        private bool _settingsOpen;
        private bool _panelOpen;
        private bool _closing;
        private bool _positionInitialized;
        private bool _animationsInitialized;
        private bool _dragging;
        private Vector2 _dragOffset;
        private Rect _windowRect = new Rect(0f, 0f, WindowWidth, WindowHeight);

        private void Update()
        {
            // Animations keep running while we wait for the next hierarchy check so
            // opening and closing feel smooth.
            if (Time.unscaledTime < _nextCheckTime)
            {
                UpdateAnimations();
                return;
            }

            _nextCheckTime = Time.unscaledTime + CheckInterval;

            bool settingsOpen = IsSettingsScreenOpen();
            if (settingsOpen && !_settingsOpen)
            {
                // Reset the window every time the settings screen is opened so the
                // fade-in animation and the saved toggle states are in sync.
                _panelOpen = true;
                _closing = false;
                _panelAlpha = 0f;
                _animationsInitialized = false;
            }

            _settingsOpen = settingsOpen;
            UpdateAnimations();
        }

        private void OnGUI()
        {
            if (!_settingsOpen || !_panelOpen)
            {
                return;
            }

            // GUI.skin is only valid during OnGUI, so the shared theme is created here.
            ModernUI.EnsureInitialized();
            ModernUI.ApplyScale();

            _uiScale = ModernUI.Scale;
            UpdateWindowBounds();
            InitializeAnimations();
            HandleWindowDragging();

            // Fade the whole window by tinting its draw color.
            Color previousColor = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, _panelAlpha);
            DrawWindow();
            GUI.color = previousColor;
        }

        /// <summary>
        /// True when the player is looking at any settings screen: the main menu
        /// settings panel or the in-game pause menu settings panel.
        /// </summary>
        private static bool IsSettingsScreenOpen()
        {
            SettingsOption[] options = FindObjectsOfType<SettingsOption>();
            foreach (SettingsOption option in options)
            {
                if (option != null && option.isActiveAndEnabled)
                {
                    return true;
                }
            }

            QuickMenuManager quickMenu = FindObjectOfType<QuickMenuManager>();
            return quickMenu != null
                && quickMenu.isMenuOpen
                && quickMenu.settingsPanel != null
                && quickMenu.settingsPanel.activeInHierarchy;
        }

        private void InitializeAnimations()
        {
            if (_animationsInitialized)
            {
                return;
            }

            // Start the switches in their real positions so they do not slide on open.
            _tipsTransition = ModConfig.TipsEnabled != null && ModConfig.TipsEnabled.Value ? 1f : 0f;
            _easyModeTransition = ModConfig.EasyModeEnabled != null && ModConfig.EasyModeEnabled.Value ? 1f : 0f;
            _animationsInitialized = true;
        }

        private void UpdateAnimations()
        {
            float delta = Time.unscaledDeltaTime;

            float tipsTarget = ModConfig.TipsEnabled != null && ModConfig.TipsEnabled.Value ? 1f : 0f;
            float easyModeTarget = ModConfig.EasyModeEnabled != null && ModConfig.EasyModeEnabled.Value ? 1f : 0f;

            _tipsTransition = Mathf.MoveTowards(_tipsTransition, tipsTarget, delta * 7f);
            _easyModeTransition = Mathf.MoveTowards(_easyModeTransition, easyModeTarget, delta * 7f);
            _tipsPress = Mathf.MoveTowards(_tipsPress, 0f, delta * 6f);
            _easyModePress = Mathf.MoveTowards(_easyModePress, 0f, delta * 6f);

            if (_closing)
            {
                _panelAlpha = Mathf.MoveTowards(_panelAlpha, 0f, delta * 6f);
                if (_panelAlpha <= 0f)
                {
                    _panelOpen = false;
                    _closing = false;
                }
            }
            else
            {
                _panelAlpha = Mathf.MoveTowards(_panelAlpha, 1f, delta * 6f);
            }
        }

        private void DrawWindow()
        {
            // Soft drop shadow behind the card.
            GUI.Box(
                new Rect(
                    _windowRect.x,
                    _windowRect.y + 6f * _uiScale,
                    _windowRect.width,
                    _windowRect.height),
                GUIContent.none,
                ModernUI.ShadowStyle);

            // Main card with border.
            GUI.Box(_windowRect, GUIContent.none, ModernUI.CardStyle);

            DrawHeader();
            DrawSettingCard(
                Setting.Tips,
                ScaleRect(20f, 92f, WindowWidth - 40f, 88f),
                "Gameplay tips",
                "Show a short handbook tip the first time you use a game mechanic.",
                ModConfig.TipsEnabled.Value,
                _tipsTransition,
                _tipsPress);
            DrawSettingCard(
                Setting.EasyMode,
                ScaleRect(20f, 188f, WindowWidth - 40f, 88f),
                "Easy Mode",
                DescribeEasyMode(),
                ModConfig.EasyModeEnabled.Value,
                _easyModeTransition,
                _easyModePress);
            DrawFooter();
        }

        /// <summary>
        /// Builds the Easy Mode description with the current teleport key so the panel
        /// stays accurate when the key is changed in the config file.
        /// </summary>
        private static string DescribeEasyMode()
        {
            string key = ModConfig.TeleportKey != null
                ? ModConfig.TeleportKey.Value.MainKey.ToString()
                : "F2";

            return $"Boosted movement, no fall damage, and press {key} to teleport to the ship.";
        }

        private void DrawHeader()
        {
            // Amber brand dot followed by the title.
            GUI.DrawTexture(
                ScaleRect(28f, 27f, 10f, 10f),
                ModernUI.AccentTexture);

            GUI.Label(
                ScaleRect(48f, 16f, WindowWidth - 130f, 32f),
                "Employee Handbook",
                ModernUI.TitleStyle);

            GUI.Label(
                ScaleRect(48f, 48f, WindowWidth - 130f, 22f),
                "Configure how the handbook helps you during a run.",
                ModernUI.SubtitleStyle);

            // Close button hides the panel until the settings screen is opened again.
            Rect closeButton = ScaleRect(WindowWidth - 54f, 18f, 34f, 34f);
            if (GUI.Button(closeButton, "×", ModernUI.CloseButtonStyle))
            {
                _closing = true;
                _dragging = false;
            }
        }

        private void DrawSettingCard(
            Setting setting,
            Rect card,
            string title,
            string description,
            bool value,
            float transition,
            float press)
        {
            bool hovered = card.Contains(Event.current.mousePosition);
            if (hovered)
            {
                GUI.Box(card, GUIContent.none, ModernUI.RowHoverStyle);
            }

            // Thin accent bar on the left edge of the card.
            GUI.DrawTexture(
                new Rect(card.x, card.y + 18f * _uiScale, 3f * _uiScale, card.height - 36f * _uiScale),
                ModernUI.AccentTexture);

            GUI.Label(
                new Rect(
                    card.x + 24f * _uiScale,
                    card.y + 17f * _uiScale,
                    320f * _uiScale,
                    24f * _uiScale),
                title,
                ModernUI.RowTitleStyle);

            GUI.Label(
                new Rect(
                    card.x + 24f * _uiScale,
                    card.y + 43f * _uiScale,
                    card.width - 160f * _uiScale,
                    34f * _uiScale),
                description,
                ModernUI.RowSubtitleStyle);

            // Invisible click target placed exactly over the switch.
            Rect switchRect = new Rect(
                card.xMax - 78f * _uiScale,
                card.y + 21f * _uiScale,
                58f * _uiScale,
                30f * _uiScale);

            if (GUI.Button(switchRect, GUIContent.none, ModernUI.ClickStyle))
            {
                if (setting == Setting.Tips)
                {
                    ModConfig.TipsEnabled.Value = !value;
                    _tipsPress = 1f;
                }
                else
                {
                    ModConfig.EasyModeEnabled.Value = !value;
                    _easyModePress = 1f;
                }

                // Update the local value so the state label changes on the same frame.
                value = !value;
            }

            DrawSwitch(switchRect, transition, press);

            GUI.Label(
                new Rect(
                    card.xMax - 92f * _uiScale,
                    card.y + 56f * _uiScale,
                    86f * _uiScale,
                    16f * _uiScale),
                value ? "ON" : "OFF",
                value ? ModernUI.StatusOnStyle : ModernUI.StatusStyle);
        }

        /// <summary>
        /// Draws the pill track, the moving knob and the on/off color blend.
        /// </summary>
        private void DrawSwitch(Rect track, float transition, float press)
        {
            // Small press squash gives the switch a tactile feel.
            float pressScale = Mathf.Lerp(1f, 0.95f, press);
            Rect scaled = ScaleAroundCenter(track, pressScale);

            // Off track is always drawn first; the on track fades in on top of it.
            GUI.DrawTexture(scaled, ModernUI.ToggleOffTexture, ScaleMode.StretchToFill, true);

            if (transition > 0.001f)
            {
                Color previousColor = GUI.color;
                GUI.color = new Color(1f, 1f, 1f, transition);
                GUI.DrawTexture(scaled, ModernUI.ToggleOnTexture, ScaleMode.StretchToFill, true);
                GUI.color = previousColor;
            }

            float knobSize = scaled.height - 6f * _uiScale;
            float left = scaled.x + 3f * _uiScale;
            float right = scaled.xMax - knobSize - 3f * _uiScale;
            float knobX = Mathf.Lerp(left, right, transition);

            GUI.DrawTexture(
                new Rect(
                    knobX,
                    scaled.y + (scaled.height - knobSize) / 2f,
                    knobSize,
                    knobSize),
                ModernUI.KnobTexture,
                ScaleMode.StretchToFill,
                true);
        }

        private void DrawFooter()
        {
            GUI.DrawTexture(
                ScaleRect(20f, WindowHeight - 40f, WindowWidth - 40f, 1f),
                ModernUI.ProgressTrackTexture);

            GUI.Label(
                ScaleRect(22f, WindowHeight - 30f, 340f, 18f),
                "Changes are saved automatically.",
                ModernUI.FooterStyle);

            GUI.Label(
                ScaleRect(WindowWidth - 100f, WindowHeight - 30f, 78f, 18f),
                "v" + Plugin.modVersion,
                ModernUI.FooterStyle);
        }

        private Rect ScaleRect(float x, float y, float width, float height)
        {
            return new Rect(
                _windowRect.x + x * _uiScale,
                _windowRect.y + y * _uiScale,
                width * _uiScale,
                height * _uiScale);
        }

        private static Rect ScaleAroundCenter(Rect rect, float scale)
        {
            float width = rect.width * scale;
            float height = rect.height * scale;
            return new Rect(
                rect.center.x - width / 2f,
                rect.center.y - height / 2f,
                width,
                height);
        }

        private void HandleWindowDragging()
        {
            if (_closing)
            {
                return;
            }

            Event currentEvent = Event.current;
            Rect titlebarDragArea = ScaleRect(1f, 1f, WindowWidth - 66f, 80f);

            if (currentEvent.type == EventType.MouseDown
                && currentEvent.button == 0
                && titlebarDragArea.Contains(currentEvent.mousePosition))
            {
                _dragging = true;
                _dragOffset = currentEvent.mousePosition - new Vector2(_windowRect.x, _windowRect.y);
                currentEvent.Use();
            }
            else if (currentEvent.type == EventType.MouseDrag && _dragging)
            {
                _windowRect.position = currentEvent.mousePosition - _dragOffset;
                ClampWindowPosition();
                currentEvent.Use();
            }
            else if (currentEvent.type == EventType.MouseUp && _dragging)
            {
                _dragging = false;
                currentEvent.Use();
            }
        }

        private void UpdateWindowBounds()
        {
            // The whole window uses the shared theme scale so text and rectangles stay
            // proportional at every resolution.
            _windowRect.width = WindowWidth * _uiScale;
            _windowRect.height = WindowHeight * _uiScale;

            if (!_positionInitialized)
            {
                // Start on the right side of the screen, where it does not cover the
                // game's own settings list.
                _windowRect.x = Screen.width - _windowRect.width - 28f;
                _windowRect.y = (Screen.height - _windowRect.height) / 2f;
                _positionInitialized = true;
            }

            ClampWindowPosition();
        }

        private void ClampWindowPosition()
        {
            _windowRect.x = Mathf.Clamp(_windowRect.x, 0f, Mathf.Max(0f, Screen.width - _windowRect.width));
            _windowRect.y = Mathf.Clamp(_windowRect.y, 0f, Mathf.Max(0f, Screen.height - _windowRect.height));
        }
    }
}
