using BepInEx.Configuration;
using UnityEngine;

namespace employeeHandbook.Configuration
{
    internal static class ModConfig
    {
        internal static ConfigEntry<bool> TipsEnabled { get; private set; }
        internal static ConfigEntry<bool> EasyModeEnabled { get; private set; }

        // The emergency teleport key. KeyboardShortcut is BepInEx's native type for
        // key bindings, so the key can be changed directly in the .cfg file.
        internal static ConfigEntry<KeyboardShortcut> TeleportKey { get; private set; }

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
                "Enable Easy Mode: boosted movement, no fall damage, and an emergency teleport."
            );

            // Default to F2 because it is not used by the base game.
            // The .cfg entry accepts a key name, for example "F2" or "NumPad0".
            TeleportKey = config.Bind(
                "Easy Mode",
                "TeleportKey",
                new KeyboardShortcut(KeyCode.F2),
                "Key used to teleport back to the ship while Easy Mode is enabled. Items are left behind."
            );
        }
    }
}
