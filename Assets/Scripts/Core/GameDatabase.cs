using System.Collections.Generic;
using UnityEngine;
using EmpiresRTS.Data;

namespace EmpiresRTS.Core
{
  /// <summary>
  /// Central registry for all ScriptableObject game data.
  /// Assign assets in the Inspector or use Resources.Load at runtime.
  /// </summary>
  public class GameDatabase : MonoBehaviour
  {
    [SerializeField] private List<UnitData> units = new List<UnitData>();
    [SerializeField] private List<BuildingData> buildings = new List<BuildingData>();
    [SerializeField] private List<TechData> technologies = new List<TechData>();

    private Dictionary<UnitType, UnitData> unitLookup;
    private Dictionary<BuildingType, BuildingData> buildingLookup;

    public IReadOnlyList<UnitData> Units => units;
    public IReadOnlyList<BuildingData> Buildings => buildings;
    public IReadOnlyList<TechData> Technologies => technologies;

    private void Awake()
    {
      BuildLookups();
    }

    private void BuildLookups()
    {
      unitLookup = new Dictionary<UnitType, UnitData>();
      foreach (var unit in units)
      {
        if (unit != null)
          unitLookup[unit.unitType] = unit;
      }

      buildingLookup = new Dictionary<BuildingType, BuildingData>();
      foreach (var building in buildings)
      {
        if (building != null)
          buildingLookup[building.buildingType] = building;
      }
    }

    public UnitData GetUnitData(UnitType type)
    {
      if (unitLookup != null && unitLookup.TryGetValue(type, out var data))
        return data;
      return null;
    }

    public BuildingData GetBuildingData(BuildingType type)
    {
      if (buildingLookup != null && buildingLookup.TryGetValue(type, out var data))
        return data;
      return null;
    }

    public TechData GetTechForAge(AgeType age)
    {
      foreach (var tech in technologies)
      {
        if (tech != null && tech.targetAge == age)
          return tech;
      }
      return null;
    }
  }
}
