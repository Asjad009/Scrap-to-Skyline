using System;
using System.Collections.Generic;
using UnityEngine;

namespace Games.ScrapToSkyline.Gameplay
{
    public sealed class AccentDefinition
    {
        public string Id { get; }
        public string DisplayName { get; }
        public Color RoofColor { get; }
        public Color FinialColor { get; }

        public AccentDefinition(string id, string displayName, Color roofColor, Color finialColor)
        {
            Id = id;
            DisplayName = displayName;
            RoofColor = roofColor;
            FinialColor = finialColor;
        }
    }

    public static class AccentRegistry
    {
        public const string DefaultId = "Default";
        public const string MilestoneId = "Milestone";

        private static readonly Dictionary<string, AccentDefinition> Definitions = new Dictionary<string, AccentDefinition>(StringComparer.OrdinalIgnoreCase)
        {
            {
                DefaultId,
                new AccentDefinition(DefaultId, "Default (Classic)", new Color(0.20f, 0.50f, 0.42f), new Color(0.70f, 0.58f, 0.28f))
            },
            {
                MilestoneId,
                new AccentDefinition(MilestoneId, "Skyline Milestone", new Color(0.10f, 0.65f, 0.60f), new Color(1.0f, 0.82f, 0.20f))
            }
        };

        public static AccentDefinition GetDefinition(string accentId)
        {
            if (!string.IsNullOrEmpty(accentId) && Definitions.TryGetValue(accentId, out var def))
                return def;
            return Definitions[DefaultId];
        }

        public static bool IsAccentUnlocked(string accentId, string unlockedAccents)
        {
            if (string.Equals(accentId, DefaultId, StringComparison.OrdinalIgnoreCase))
                return true;

            if (string.IsNullOrEmpty(unlockedAccents))
                return false;

            string[] tokens = unlockedAccents.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var token in tokens)
            {
                if (string.Equals(token.Trim(), accentId, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        public static string GetValidAccent(string selectedAccent, string unlockedAccents)
        {
            if (string.IsNullOrEmpty(selectedAccent))
                return DefaultId;

            if (Definitions.ContainsKey(selectedAccent) && IsAccentUnlocked(selectedAccent, unlockedAccents))
                return selectedAccent;

            return DefaultId;
        }

        public static string UnlockAccent(string accentToUnlock, string currentlyUnlocked)
        {
            if (string.IsNullOrEmpty(currentlyUnlocked))
                return $"{DefaultId},{accentToUnlock}";

            if (IsAccentUnlocked(accentToUnlock, currentlyUnlocked))
                return currentlyUnlocked;

            return $"{currentlyUnlocked},{accentToUnlock}";
        }
    }
}
