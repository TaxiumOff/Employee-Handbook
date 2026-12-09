using System;
using System.Collections.Generic;
using GameNetcodeStuff;
using employeeHandbook.Configuration;
using employeeHandbook.UI;
using UnityEngine;

namespace employeeHandbook.Tips
{
    /// <summary>
    /// Detects first-time gameplay actions and sends a handbook tip to the custom
    /// overlay. Each tip is shown at most once per game session.
    /// </summary>
    internal static class GameplayTips
    {
        private enum TipId
        {
            CriticallyInjured,
            LowHealth,
            Exhausted,
            Falling,
            Underwater,
            Ladder,
            Crouching,
            Sprinting,
            HoldingItem,
            Terminal,
            Flashlight,
            TypingChat,
            InsideFacility,
            InShip
        }

        /// <summary>
        /// A tip and the player state that unlocks it. Keeping the data in one table
        /// makes it easy to add new advice without touching the detection loop.
        /// </summary>
        private sealed class TipDefinition
        {
            internal TipId Id;
            internal string Title;
            internal string Body;
            internal Func<PlayerControllerB, bool> IsActive;
        }

        // Order matters: when several conditions are true on the same frame, the
        // most urgent tip is the one that gets queued first.
        private static readonly TipDefinition[] Definitions =
        {
            new TipDefinition
            {
                Id = TipId.CriticallyInjured,
                Title = "Critical condition",
                Body = "You are critically injured. One more hit could finish you, so break line of sight and regroup with your crew.",
                IsActive = player => player.hasBeenCriticallyInjured
            },
            new TipDefinition
            {
                Id = TipId.LowHealth,
                Title = "You are badly hurt",
                Body = "Low health is dangerous. Retreat to the ship, avoid fights, and use healing items whenever you can.",
                IsActive = player => player.health <= 40
            },
            new TipDefinition
            {
                Id = TipId.Exhausted,
                Title = "Catch your breath",
                Body = "You are exhausted. Slow down for a moment; sprinting with no stamina leaves you vulnerable.",
                IsActive = player => player.isExhausted
            },
            new TipDefinition
            {
                Id = TipId.Falling,
                Title = "Fall damage hurts",
                Body = "Falling from a height deals damage. Use ladders and railings, and be careful around dark shafts.",
                IsActive = player => player.isFallingFromJump || player.isFallingNoJump
            },
            new TipDefinition
            {
                Id = TipId.Underwater,
                Title = "Mind your oxygen",
                Body = "You have limited air underwater. Surface before the oxygen meter empties.",
                IsActive = player => player.isUnderwater
            },
            new TipDefinition
            {
                Id = TipId.Ladder,
                Title = "Climbing leaves you exposed",
                Body = "You cannot defend yourself while climbing a ladder. Check your surroundings before you go up or down.",
                IsActive = player => player.isClimbingLadder
            },
            new TipDefinition
            {
                Id = TipId.Crouching,
                Title = "Move quietly",
                Body = "Crouching reduces the noise you make and can help you avoid detection by some creatures.",
                IsActive = player => player.isCrouching
            },
            new TipDefinition
            {
                Id = TipId.Sprinting,
                Title = "Watch your stamina",
                Body = "Sprinting is fast but drains stamina quickly. Let the meter recover before a long escape.",
                IsActive = player => player.isSprinting
            },
            new TipDefinition
            {
                Id = TipId.HoldingItem,
                Title = "Scrap is money",
                Body = "Anything you carry can be sold at the Company. Heavy scrap slows you down, so plan your trips.",
                IsActive = player => player.currentlyHeldObjectServer != null
            },
            new TipDefinition
            {
                Id = TipId.Terminal,
                Title = "The terminal is your lifeline",
                Body = "Type HELP in the terminal to list commands. Use MOONS to choose a route and STORE to buy gear.",
                IsActive = player => player.inTerminalMenu
            },
            new TipDefinition
            {
                Id = TipId.Flashlight,
                Title = "Light attracts attention",
                Body = "A flashlight helps in the dark, but its beam can reveal your position. Turn it off when you need to hide.",
                IsActive = player => player.pocketedFlashlight != null
            },
            new TipDefinition
            {
                Id = TipId.TypingChat,
                Title = "Stay in touch",
                Body = "Use chat to warn your crew and share what you find. Clear callouts save lives.",
                IsActive = player => player.isTypingChat
            },
            new TipDefinition
            {
                Id = TipId.InsideFacility,
                Title = "Know your exits",
                Body = "Facilities have fire exits and side routes. Learn them early; the main entrance is not always the fastest way out.",
                IsActive = player => player.isInsideFactory
            },
            new TipDefinition
            {
                Id = TipId.InShip,
                Title = "The ship is your base",
                Body = "Use the terminal to route to moons, buy supplies, and check the map. Store scrap in the ship before you leave.",
                IsActive = player => player.isInHangarShipRoom
            }
        };

        private static readonly HashSet<TipId> ShownTips = new HashSet<TipId>();

        // A small delay between tips prevents several conditions from flooding the
        // queue on the same frame (for example right after taking a hit).
        private const float TipCooldown = 0.75f;
        private static float _nextTipTime;

        internal static void ShowFor(PlayerControllerB player)
        {
            if (player == null || ModConfig.TipsEnabled == null || !ModConfig.TipsEnabled.Value)
            {
                return;
            }

            // Only the local, controlled player should trigger tips. Remote players
            // run the same Update patch on their own machines.
            GameNetworkManager networkManager = GameNetworkManager.Instance;
            if (networkManager == null
                || player != networkManager.localPlayerController
                || !player.isPlayerControlled)
            {
                return;
            }

            float now = Time.unscaledTime;
            if (now < _nextTipTime || ShownTips.Count >= Definitions.Length)
            {
                return;
            }

            foreach (TipDefinition definition in Definitions)
            {
                if (ShownTips.Contains(definition.Id) || !definition.IsActive(player))
                {
                    continue;
                }

                // Mark the tip as shown only if it actually entered the queue.
                if (TipOverlay.Enqueue(definition.Title, definition.Body))
                {
                    ShownTips.Add(definition.Id);
                    _nextTipTime = now + TipCooldown;
                }

                return;
            }
        }
    }
}
