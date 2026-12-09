using BepInEx;
using BepInEx.Logging;
using employeeHandbook.Configuration;
using employeeHandbook.Patches;
using employeeHandbook.UI;
using HarmonyLib;
using UnityEngine;

namespace employeeHandbook
{
    [BepInPlugin(modGUID, modName, modVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string modGUID = "dev.taxium.employeeHandbook";
        public const string modName = "Employee Handbook";
        public const string modVersion = "0.1.0";

        private static readonly Harmony HarmonyInstance = new Harmony(modGUID);
        internal static readonly ManualLogSource Log = BepInEx.Logging.Logger.CreateLogSource(modGUID);

        private void Awake()
        {
            ModConfig.Initialize(Config);
            Log.LogInfo($"[{modName}] Plugin initialized (Tips: {ModConfig.TipsEnabled.Value}, Easy Mode: {ModConfig.EasyModeEnabled.Value}).");

            HarmonyInstance.PatchAll(typeof(PlayerControllerBPatch));

            GameObject uiObject = new GameObject("EmployeeHandbook_UI");
            uiObject.hideFlags = HideFlags.HideAndDontSave;
            DontDestroyOnLoad(uiObject);

            // Settings window, drawn only while the game's settings screen is open.
            uiObject.AddComponent<ModSettingsPanel>();

            // Custom tip window that replaces HUDManager.DisplayTip.
            uiObject.AddComponent<TipOverlay>();
        }
    }
}
