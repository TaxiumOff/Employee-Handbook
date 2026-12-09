using GameNetcodeStuff;
using employeeHandbook.Configuration;
using employeeHandbook.Gameplay;
using employeeHandbook.Tips;
using HarmonyLib;

namespace employeeHandbook.Patches
{
    [HarmonyPatch(typeof(PlayerControllerB))]
    internal static class PlayerControllerBPatch
    {
        // Cached accessor for the private sprintMultiplier field. Resolving it once
        // avoids the cost of reflection on every frame.
        private static AccessTools.FieldRef<PlayerControllerB, float> _sprintMultiplier;
        private static bool _sprintMultiplierResolved;

        [HarmonyPatch(nameof(PlayerControllerB.Update))]
        [HarmonyPostfix]
        private static void PostUpdate(PlayerControllerB __instance)
        {
            // Easy Mode tweaks only apply to the local, living, controlled player.
            if (ModConfig.EasyModeEnabled != null && ModConfig.EasyModeEnabled.Value)
            {
                ApplyEasyMode(__instance);
            }

            // Emergency teleport and the drowning reminder. The helper filters remote
            // players, the config value and menus by itself.
            EasyModeTeleport.Update(__instance);

            // GameplayTips filters remote players, the current config value and
            // already-shown tips, then forwards accepted advice to TipOverlay.
            GameplayTips.ShowFor(__instance);
        }

        private static void ApplyEasyMode(PlayerControllerB player)
        {
            GameNetworkManager networkManager = GameNetworkManager.Instance;
            if (player == null
                || networkManager == null
                || player != networkManager.localPlayerController
                || !player.isPlayerControlled
                || player.isPlayerDead)
            {
                return;
            }

            // Higher jumps and a larger grab range make movement and looting easier.
            player.jumpForce = 7f;
            player.grabDistance = 10f;

            // Refill stamina every frame so the player can sprint without stopping.
            player.sprintTime = 1000f;
            SetSprintMultiplier(player, 3f);

            // Disable fall damage for a gentler experience.
            player.takingFallDamage = false;
        }

        private static void SetSprintMultiplier(PlayerControllerB player, float value)
        {
            if (!_sprintMultiplierResolved)
            {
                _sprintMultiplierResolved = true;

                try
                {
                    // The field is private in PlayerControllerB, so Harmony provides
                    // a fast typed accessor without running reflection every frame.
                    _sprintMultiplier = AccessTools.FieldRefAccess<PlayerControllerB, float>("sprintMultiplier");
                }
                catch
                {
                    // If a future game version renames the field, Easy Mode still
                    // works with the other boosts instead of throwing every frame.
                    _sprintMultiplier = null;
                }
            }

            if (_sprintMultiplier != null)
            {
                _sprintMultiplier(player) = value;
            }
        }
    }
}
