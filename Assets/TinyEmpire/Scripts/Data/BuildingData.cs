using UnityEngine;

namespace TinyEmpire
{
    public enum BuildingType { House, Shop, Park, Cafe, Power }

    [CreateAssetMenu(menuName = "Tiny Empire/Building Data", fileName = "Building_")]
    public sealed class BuildingData : ScriptableObject
    {
        public string buildingId = "house";
        public string displayName = "House";
        public BuildingType type = BuildingType.House;
        [Min(0)] public int buildCost = 25;
        [Min(0)] public int incomePerTick = 1;
        [Min(0)] public int population = 2;
        public GameObject prefab;
    }
}
