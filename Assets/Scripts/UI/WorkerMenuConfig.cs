using System.Collections.Generic;
using EmpiresRTS.Data;

namespace EmpiresRTS.UI
{
    public enum WorkerTab { Gather, Economy, Military }

    public struct WorkerMenuEntry
    {
        public GameIcon Icon;
        public string Label;
        public ResourceType? GatherType;
        public bool IsFish;
        public BuildingType? BuildType;
    }

    public static class WorkerMenuConfig
    {
        public static readonly WorkerMenuEntry[] GatherEntries =
        {
            new WorkerMenuEntry { Icon = GameIcon.Food, Label = "Yiyecek", GatherType = ResourceType.Food },
            new WorkerMenuEntry { Icon = GameIcon.Wood, Label = "Odun", GatherType = ResourceType.Wood },
            new WorkerMenuEntry { Icon = GameIcon.Fish, Label = "Balik", IsFish = true },
            new WorkerMenuEntry { Icon = GameIcon.Gold, Label = "Altin", GatherType = ResourceType.Gold },
            new WorkerMenuEntry { Icon = GameIcon.Stone, Label = "Tas", GatherType = ResourceType.Stone },
        };

        public static readonly WorkerMenuEntry[] EconomyEntries =
        {
            new WorkerMenuEntry { Icon = GameIcon.House, Label = "Ev", BuildType = BuildingType.House },
            new WorkerMenuEntry { Icon = GameIcon.LumberCamp, Label = "Oduncu", BuildType = BuildingType.LumberCamp },
            new WorkerMenuEntry { Icon = GameIcon.MiningCamp, Label = "Maden", BuildType = BuildingType.MiningCamp },
            new WorkerMenuEntry { Icon = GameIcon.Mill, Label = "Degirmen", BuildType = BuildingType.Mill },
        };

        public static readonly WorkerMenuEntry[] MilitaryEntries =
        {
            new WorkerMenuEntry { Icon = GameIcon.Wall, Label = "Sur", BuildType = BuildingType.Wall },
            new WorkerMenuEntry { Icon = GameIcon.Tower, Label = "Kule", BuildType = BuildingType.WatchTower },
            new WorkerMenuEntry { Icon = GameIcon.Barracks, Label = "Kisla", BuildType = BuildingType.Barracks },
            new WorkerMenuEntry { Icon = GameIcon.Castle, Label = "Kale", BuildType = BuildingType.Castle },
        };

        public static WorkerMenuEntry[] GetEntries(WorkerTab tab)
        {
            switch (tab)
            {
                case WorkerTab.Gather: return GatherEntries;
                case WorkerTab.Economy: return EconomyEntries;
                case WorkerTab.Military: return MilitaryEntries;
                default: return GatherEntries;
            }
        }
    }
}
