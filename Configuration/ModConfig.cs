using BepInEx.Configuration;

namespace employeeHandbook.Configuration
{
    internal static class ModConfig
    {
        internal static ConfigEntry<bool> TipsEnabled { get; private set; }
        internal static ConfigEntry<bool> EasyModeEnabled { get; private set; }

        // Keep configuration binding in one place so the UI and gameplay use the same entries.
        internal static void Initialize(ConfigFile config)
        {
            TipsEnabled = config.Bind(
                "General",
                "EnableTips",
                true,
                "Show helpful gameplay tips when you perform actions for the first time."
            );

            EasyModeEnabled = config.Bind(
                "General",
                "EnableEasyMode",
                false,
                "Enable Easy Mode gameplay changes (coming soon)."
            );
        }
    }
}
