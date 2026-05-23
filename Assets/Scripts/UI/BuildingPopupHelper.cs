using UnityEngine;
using EmpiresRTS.Buildings;
using EmpiresRTS.Core;
using EmpiresRTS.Data;
using EmpiresRTS.Units;

namespace EmpiresRTS.UI
{
  public static class BuildingPopupHelper
  {
    public static GameIcon GetBuildingIcon(BuildingType type) => type switch
    {
      BuildingType.House => GameIcon.House,
      BuildingType.Barracks => GameIcon.Barracks,
      BuildingType.LumberCamp => GameIcon.LumberCamp,
      BuildingType.MiningCamp => GameIcon.MiningCamp,
      BuildingType.Mill => GameIcon.Mill,
      BuildingType.ArcheryRange => GameIcon.ArcheryRange,
      BuildingType.Stable => GameIcon.Stable,
      BuildingType.Wall => GameIcon.Wall,
      BuildingType.WatchTower => GameIcon.Tower,
      BuildingType.Castle => GameIcon.Castle,
      _ => GameIcon.Build
    };

    public static GameIcon GetUnitIcon(UnitType type) => type switch
    {
      UnitType.Villager => GameIcon.Worker,
      UnitType.Archer => GameIcon.ArcheryRange,
      UnitType.Knight => GameIcon.Stable,
      _ => GameIcon.Barracks
    };

    public static string GetBuildingTitle(BuildingType type) =>
        BuildingUnlocks.GetDisplayName(type);

    public static string GetUnitDisplayName(UnitType type) => type switch
    {
      UnitType.Villager => "Koylu",
      UnitType.Militia => "Milis",
      UnitType.Spearman => "Mizrakli",
      UnitType.Archer => "Okcu",
      UnitType.Knight => "Suvari",
      _ => type.ToString()
    };

    public static string GetBuildingInfo(Building building)
    {
      if (building == null || building.Data == null) return "";
      var d = building.Data;

      if (!building.IsConstructed)
        return $"Insaat: %{Mathf.RoundToInt(building.BuildProgressRatio * 100f)}";

      switch (d.buildingType)
      {
        case BuildingType.House:
          return $"+{d.providesPopulation} nufus kapasitesi";
        case BuildingType.LumberCamp:
          return "Odun depo noktasi";
        case BuildingType.MiningCamp:
          return "Tas / altin depo";
        case BuildingType.Mill:
          return "Yiyecek depo";
        case BuildingType.WatchTower:
          return "Savunma kulesi";
        case BuildingType.Wall:
          return "Sur duvari";
        case BuildingType.Castle:
          return "Ileri uretim ve savunma";
        default:
          return d.canTrainUnits ? "Birim uretilebilir" : "";
      }
    }

    public static bool TryTrainUnit(Building building, Player player, UnitType unitType)
    {
      if (building == null || player == null || !building.IsConstructed) return false;

      var data = UnitFactory.GetUnitData(unitType);
      if (data == null) return false;

      if (player.CurrentAge < data.requiredAge)
      {
        MobileUI.ShowToast($"Gerekli cag: {BuildingUnlocks.AgeDisplayName(data.requiredAge)}");
        return false;
      }

      if (!building.Queue.CanEnqueue)
      {
        MobileUI.ShowToast($"Kuyruk dolu ({ProductionQueue.MaxSize}/{ProductionQueue.MaxSize})");
        return false;
      }

      if (player.Population + building.Queue.TotalCount >= player.PopulationCap)
      {
        MobileUI.ShowToast($"Nufus dolu ({player.Population}/{player.PopulationCap})");
        return false;
      }

      if (!player.CanAfford(data.GetCosts()))
      {
        MobileUI.ShowToast(ResourceHelper.GetShortageMessage(player, data.GetCosts()));
        return false;
      }

      if (building.TryQueueUnit(data))
      {
        int n = building.Queue.TotalCount;
        MobileUI.ShowToast($"{GetUnitDisplayName(unitType)} uretiliyor ({n}/{ProductionQueue.MaxSize})");
        return true;
      }

      MobileUI.ShowToast("Uretim baslatilamadi");
      return false;
    }
  }
}
