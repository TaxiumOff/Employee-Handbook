using GameNetcodeStuff;
using employeeHandbook.Configuration;
using employeeHandbook.Tips;
using HarmonyLib;

namespace employeeHandbook.Patches
{
    [HarmonyPatch(typeof(PlayerControllerB))]
    internal static class PlayerControllerBPatch
    {
        [HarmonyPatch(nameof(PlayerControllerB.Update))]
        [HarmonyPostfix]
        private static void ShowTips(PlayerControllerB __instance)
        {
            // GameplayTips filters remote players, the current config value and
            // already-shown tips, then forwards accepted advice to TipOverlay.
            GameplayTips.ShowFor(__instance);

            // Easy Mode is a stored setting for now; this hook is where its gameplay
            // changes will be applied in a future update.
            if (ModConfig.EasyModeEnabled.Value)
            {
                ApplyEasyMode();
            }
        }

        private static void ApplyEasyMode()
        {
            // Intentionally empty until Easy Mode gameplay changes are implemented.
        }
    }
}
