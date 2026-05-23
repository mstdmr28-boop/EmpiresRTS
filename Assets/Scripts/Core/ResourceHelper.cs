using System.Collections.Generic;
using System.Text;
using EmpiresRTS.Data;

namespace EmpiresRTS.Core
{
    public static class ResourceHelper
    {
        public static string GetDisplayName(ResourceType type)
        {
            return type switch
            {
                ResourceType.Food => "Yiyecek",
                ResourceType.Wood => "Odun",
                ResourceType.Stone => "Tas",
                ResourceType.Gold => "Altin",
                _ => type.ToString()
            };
        }

        /// <summary>Eksik kaynaklari "Yiyecek 120/200, Odun 30/100" formatinda dondurur.</summary>
        public static string GetShortageMessage(Player player, ResourceCost[] costs)
        {
            if (player == null || costs == null || costs.Length == 0)
                return "Kaynak yetersiz";

            var missing = new List<string>();
            foreach (var cost in costs)
            {
                if (cost.amount <= 0) continue;
                int have = player.GetResource(cost.type);
                if (have < cost.amount)
                    missing.Add($"{GetDisplayName(cost.type)} {have}/{cost.amount}");
            }

            if (missing.Count == 0) return null;
            return "Eksik: " + string.Join(", ", missing);
        }

        public static string FormatCosts(ResourceCost[] costs)
        {
            if (costs == null || costs.Length == 0) return "";
            var sb = new StringBuilder();
            foreach (var c in costs)
            {
                if (c.amount <= 0) continue;
                if (sb.Length > 0) sb.Append(", ");
                sb.Append($"{GetDisplayName(c.type)} {c.amount}");
            }
            return sb.ToString();
        }
    }
}
