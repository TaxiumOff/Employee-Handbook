using GameNetcodeStuff;
using employeeHandbook.Configuration;
using employeeHandbook.UI;
using UnityEngine;

namespace employeeHandbook.Gameplay
{
    /// <summary>
    /// Easy Mode rescue feature.
    ///
    /// While Easy Mode is enabled the local employee can press a configurable key to
    /// teleport back to the ship. Everything carried is dropped first, so the rescue
    /// cannot be used to move scrap out of the facility. When the player starts to
    /// drown, the custom tip overlay explains that the teleport key is available.
    /// </summary>
    internal static class EasyModeTeleport
    {
        // Prevents a single key press from being handled more than once through
        // overlapping update paths.
        private const float TeleportCooldown = 1.5f;

        // The drowning hint appears once the oxygen timer is low enough to be urgent.
        private const float DrowningHintThreshold = 0.55f;

        private static float _nextTeleportTime;
        private static bool _drowningHintShown;
        private static QuickMenuManager _quickMenu;

        internal static void Update(PlayerControllerB player)
        {
            // Easy Mode is optional and is read live so the switch applies immediately.
            if (player == null
                || ModConfig.EasyModeEnabled == null
                || !ModConfig.EasyModeEnabled.Value)
            {
                return;
            }

            // Only the local, living, controlled player may use the rescue teleport.
            GameNetworkManager networkManager = GameNetworkManager.Instance;
            if (networkManager == null
                || player != networkManager.localPlayerController
                || !player.isPlayerControlled
                || player.isPlayerDead)
            {
                _drowningHintShown = false;
                return;
            }

            StartOfRound round = StartOfRound.Instance;
            if (round == null)
            {
                return;
            }

            // Do not read the key while the game expects text input or a menu is open.
            if (IsInputBlocked(player))
            {
                return;
            }

            UpdateDrowningHint(player, round);

            // No need to teleport when the employee is already aboard the ship.
            if (player.isInHangarShipRoom)
            {
                return;
            }

            if (ModConfig.TeleportKey == null || Time.unscaledTime < _nextTeleportTime)
            {
                return;
            }

            if (!ModConfig.TeleportKey.Value.IsDown())
            {
                return;
            }

            TeleportToShip(player, round);
        }

        private static void UpdateDrowningHint(PlayerControllerB player, StartOfRound round)
        {
            bool drowning = player.isUnderwater && round.drowningTimer <= DrowningHintThreshold;
            if (!drowning)
            {
                // Allow the hint to appear again on the next dive.
                _drowningHintShown = false;
                return;
            }

            if (_drowningHintShown)
            {
                return;
            }

            // This hint is marked as critical so it stays visible even when the
            // regular gameplay tips are disabled.
            bool enqueued = TipOverlay.Enqueue(
                "You are drowning!",
                $"Press {GetKeyLabel()} to teleport back to the ship. Everything you are carrying will be left behind.",
                true);

            // If the queue is full, try again next frame instead of losing the hint.
            _drowningHintShown = enqueued;
        }

        private static void TeleportToShip(PlayerControllerB player, StartOfRound round)
        {
            Transform[] spawnPositions = round.playerSpawnPositions;
            if (spawnPositions == null || spawnPositions.Length == 0 || spawnPositions[0] == null)
            {
                return;
            }

            // Leave every carried item behind. This mirrors the game's own ship
            // teleporter and prevents using Easy Mode to smuggle scrap to safety.
            if (player.localItemHolder != null && player.playerEye != null)
            {
                player.DropAllHeldItemsAndSync(
                    player.transform.position,
                    player.localItemHolder.position,
                    player.localItemHolder.eulerAngles,
                    player.playerEye.position,
                    player.playerEye.eulerAngles);
            }
            else
            {
                // Fallback for unusual states where the item holder is missing.
                player.DropAllHeldItems(true);
            }

            // Match the room flags used by the vanilla ship teleporter.
            player.isInElevator = true;
            player.isInHangarShipRoom = true;
            player.isInsideFactory = false;
            player.averageVelocity = 0f;
            player.velocityLastFrame = Vector3.zero;

            // playerSpawnPositions[0] is the spawn point inside the ship. The game's
            // own out-of-bounds rescue uses the same destination.
            player.TeleportPlayer(spawnPositions[0].position, true, 160f, false, true);

            // Small visual confirmation, matching the vanilla teleporter effect.
            if (player.beamUpParticle != null)
            {
                player.beamUpParticle.Play();
            }

            _nextTeleportTime = Time.unscaledTime + TeleportCooldown;
            _drowningHintShown = false;

            // Tell the player what happened, including that their items stayed behind.
            TipOverlay.Enqueue(
                "Emergency teleport",
                "Easy Mode brought you back to the ship. Your items were left behind.",
                true);
        }

        private static bool IsInputBlocked(PlayerControllerB player)
        {
            // The terminal and chat capture the keyboard, so the teleport key must not
            // be read while either of them has focus.
            if (player.inTerminalMenu || player.isTypingChat)
            {
                return true;
            }

            // Cache the manager: it persists across scenes, but reload the reference
            // if it was destroyed by a scene transition.
            if (_quickMenu == null)
            {
                _quickMenu = Object.FindObjectOfType<QuickMenuManager>();
            }

            return _quickMenu != null && _quickMenu.isMenuOpen;
        }

        private static string GetKeyLabel()
        {
            return ModConfig.TeleportKey != null
                ? ModConfig.TeleportKey.Value.MainKey.ToString()
                : "F2";
        }
    }
}
