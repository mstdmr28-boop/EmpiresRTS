using System.Collections.Generic;
using EmpiresRTS.Data;

namespace EmpiresRTS.UI
{
    public static class BuildingUnlocks
    {
        public static readonly BuildingType[] AllBuildables =
        {
            BuildingType.House,
            BuildingType.Mill,
            BuildingType.LumberCamp,
            BuildingType.MiningCamp,
            BuildingType.Barracks,
            BuildingType.ArcheryRange,
            BuildingType.Stable
        };

        public static bool IsUnlocked(BuildingType type, AgeType age)
        {
            return GetRequiredAge(type) <= age;
        }

        public static AgeType GetRequiredAge(BuildingType type)
        {
            switch (type)
            {
                case BuildingType.House:
                case BuildingType.Mill:
                case BuildingType.LumberCamp:
                case BuildingType.MiningCamp:
                    return AgeType.Dark;
                case BuildingType.Barracks:
                    return AgeType.Feudal;
                case BuildingType.ArcheryRange:
                case BuildingType.Stable:
                    return AgeType.Castle;
                default:
                    return AgeType.Imperial;
            }
        }

        public static string GetDisplayName(BuildingType type)
        {
            switch (type)
            {
                case BuildingType.House: return "Ev";
                case BuildingType.Mill: return "Degirmen";
                case BuildingType.LumberCamp: return "Oduncu Kampi";
                case BuildingType.MiningCamp: return "Madenci Kampi";
                case BuildingType.Barracks: return "Kisla";
                case BuildingType.ArcheryRange: return "Okcu";
                case BuildingType.Stable: return "Ahir";
                case BuildingType.Wall: return "Sur";
                case BuildingType.WatchTower: return "Okcu Kulesi";
                case BuildingType.Castle: return "Kale";
                default: return type.ToString();
            }
        }

        public static List<BuildingType> GetAvailableBuildings(AgeType age)
        {
            var list = new List<BuildingType>();
            foreach (var type in AllBuildables)
            {
                if (IsUnlocked(type, age))
                    list.Add(type);
            }
            return list;
        }

        public static string AgeDisplayName(AgeType age)
        {
            switch (age)
            {
                case AgeType.Dark: return "Karanlik Cag";
                case AgeType.Feudal: return "Feodal Cag";
                case AgeType.Castle: return "Kale Cagi";
                case AgeType.Imperial: return "Imparatorluk";
                default: return age.ToString();
            }
        }

        public static AgeType GetNextAge(AgeType current)
        {
            return current switch
            {
                AgeType.Dark => AgeType.Feudal,
                AgeType.Feudal => AgeType.Castle,
                AgeType.Castle => AgeType.Imperial,
                _ => AgeType.Imperial
            };
        }
    }
}
