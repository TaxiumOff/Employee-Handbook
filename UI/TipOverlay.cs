using System.Collections.Generic;
using GameNetcodeStuff;
using employeeHandbook.Configuration;
using UnityEngine;

namespace employeeHandbook.UI
{
    /// <summary>
    /// Custom tip window that replaces HUDManager.DisplayTip.
    ///
    /// Tips are queued so several first-time actions cannot overwrite each other.
    /// Only one tip is visible at a time, with a short fade/slide animation and a
    /// progress bar showing how long it will stay on screen.
    /// </summary>
    internal sealed class TipOverlay : MonoBehaviour
    {
        private struct Tip
        {
            internal string Title;
            internal string Body;
            // Critical tips are Easy Mode safety hints. They stay visible even when
            // the regular handbook tips are turned off.
            internal bool IsCritical;
        }

        private const int MaxQueuedTips = 6;
        private const float FadeInDuration = 0.25f;
        private const float FadeOutDuration = 0.35f;
        private const float MinDuration = 5.5f;
        private const float MaxDuration = 8f;

        private static readonly Queue<Tip> Pending = new Queue<Tip>();

        private Tip _current;
        private bool _hasTip;
        private bool _currentIsCritical;
        private float _elapsed;
        private float _duration;
        private QuickMenuManager _quickMenu;

        /// <summary>
        /// Adds a tip to the queue. Returns false when the queue is full so the
        /// caller can try again on a later frame instead of losing the tip.
        /// </summary>
        internal static bool Enqueue(string title, string body, bool critical = false)
        {
            if (Pending.Count >= MaxQueuedTips)
            {
                return false;
            }

            Pending.Enqueue(new Tip { Title = title, Body = body, IsCritical = critical });
            return true;
        }

        private void Update()
        {
            bool tipsEnabled = ModConfig.TipsEnabled == null || ModConfig.TipsEnabled.Value;

            // Turning regular tips off should remove normal advice, but urgent Easy
            // Mode hints (such as the drowning teleport reminder) must stay visible.
            if (!tipsEnabled)
            {
                if (_hasTip && !_currentIsCritical)
                {
                    _hasTip = false;
                }

                if (HasNonCriticalPending())
                {
                    DiscardNonCriticalTips();
                }
            }

            if (_hasTip && _elapsed >= _duration)
            {
                _hasTip = false;
            }

            if (!_hasTip && !TryDequeue())
            {
                return;
            }

            // Freeze the timer while the HUD is not ready, no local player exists, or
            // a menu is open so the player never misses a tip behind the pause screen.
            if (!IsGameplayReady())
            {
                return;
            }

            _elapsed += Time.unscaledDeltaTime;
        }

        private bool TryDequeue()
        {
            if (Pending.Count == 0)
            {
                return false;
            }

            _current = Pending.Dequeue();
            _currentIsCritical = _current.IsCritical;
            _hasTip = true;
            _elapsed = 0f;

            // Longer messages stay on screen longer, but never forever.
            _duration = Mathf.Clamp(
                MinDuration + _current.Body.Length * 0.045f,
                MinDuration,
                MaxDuration);

            return true;
        }

        /// <summary>
        /// True when the queue still contains at least one regular (non-critical) tip.
        /// </summary>
        private static bool HasNonCriticalPending()
        {
            foreach (Tip tip in Pending)
            {
                if (!tip.IsCritical)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Removes regular tips from the queue while keeping critical hints in order.
        /// </summary>
        private static void DiscardNonCriticalTips()
        {
            int count = Pending.Count;
            for (int i = 0; i < count; i++)
            {
                Tip tip = Pending.Dequeue();
                if (tip.IsCritical)
                {
                    Pending.Enqueue(tip);
                }
            }
        }

        private void OnGUI()
        {
            if (!_hasTip || !IsGameplayReady())
            {
                return;
            }

            ModernUI.EnsureInitialized();
            ModernUI.ApplyScale();

            float scale = ModernUI.Scale;

            float fadeIn = Mathf.Clamp01(_elapsed / FadeInDuration);
            float fadeOut = Mathf.Clamp01((_duration - _elapsed) / FadeOutDuration);
            float alpha = Mathf.SmoothStep(0f, 1f, Mathf.Min(fadeIn, fadeOut));

            if (alpha <= 0.001f)
            {
                return;
            }

            float horizontalPadding = 18f * scale;
            float accentWidth = 3f * scale;
            float textInset = accentWidth + 14f * scale;
            float width = Mathf.Min(Screen.width - 80f * scale, 560f * scale);
            float contentWidth = width - horizontalPadding * 2f - textInset;

            float titleHeight = ModernUI.TipTitleStyle.CalcHeight(
                new GUIContent(_current.Title), contentWidth);
            float bodyHeight = ModernUI.TipBodyStyle.CalcHeight(
                new GUIContent(_current.Body), contentWidth);

            float height = Mathf.Max(
                88f * scale,
                horizontalPadding + titleHeight + 6f * scale + bodyHeight + horizontalPadding + 10f * scale);

            // Slide up slightly while fading in.
            float y = 92f * scale + (1f - alpha) * 14f * scale;
            Rect card = new Rect(
                (Screen.width - width) / 2f,
                y,
                width,
                height);

            Color previousColor = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, alpha);

            // Soft shadow, then the rounded card.
            GUI.Box(
                new Rect(card.x, card.y + 5f * scale, card.width, card.height),
                GUIContent.none,
                ModernUI.ShadowStyle);
            GUI.Box(card, GUIContent.none, ModernUI.TipCardStyle);

            // Accent bar on the left side of the card.
            GUI.DrawTexture(
                new Rect(
                    card.x + horizontalPadding,
                    card.y + horizontalPadding,
                    accentWidth,
                    card.height - horizontalPadding - 10f * scale),
                ModernUI.AccentTexture);

            float textX = card.x + horizontalPadding + textInset;
            GUI.Label(
                new Rect(textX, card.y + horizontalPadding, contentWidth, titleHeight),
                _current.Title,
                ModernUI.TipTitleStyle);
            GUI.Label(
                new Rect(
                    textX,
                    card.y + horizontalPadding + titleHeight + 6f * scale,
                    contentWidth,
                    bodyHeight),
                _current.Body,
                ModernUI.TipBodyStyle);

            // Progress bar at the bottom of the card.
            float remaining = Mathf.Clamp01(1f - _elapsed / _duration);
            Rect track = new Rect(
                card.x + horizontalPadding,
                card.yMax - 10f * scale,
                card.width - horizontalPadding * 2f,
                3f * scale);

            GUI.DrawTexture(track, ModernUI.ProgressTrackTexture);
            if (remaining > 0f)
            {
                GUI.DrawTexture(
                    new Rect(track.x, track.y, track.width * remaining, track.height),
                    ModernUI.AccentTexture);
            }

            GUI.color = previousColor;
        }

        private bool IsMenuOpen()
        {
            // Cache the manager: it is a persistent object, but reload the reference
            // if it was destroyed by a scene transition.
            if (_quickMenu == null)
            {
                _quickMenu = FindObjectOfType<QuickMenuManager>();
            }

            return _quickMenu != null && _quickMenu.isMenuOpen;
        }

        /// <summary>
        /// Tips only exist during an actual run: the HUD must be loaded, a local
        /// player must be controlled, and no pause/settings menu may be open.
        /// </summary>
        private bool IsGameplayReady()
        {
            if (HUDManager.Instance == null || IsMenuOpen())
            {
                return false;
            }

            GameNetworkManager networkManager = GameNetworkManager.Instance;
            PlayerControllerB localPlayer = networkManager != null
                ? networkManager.localPlayerController
                : null;

            return localPlayer != null && localPlayer.isPlayerControlled;
        }
    }
}
