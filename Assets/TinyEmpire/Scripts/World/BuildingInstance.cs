using UnityEngine;

namespace TinyEmpire
{
    public sealed class BuildingInstance : MonoBehaviour
    {
        public BuildingData data;
        public Vector2Int cell;

        public void Initialize(BuildingData buildingData, Vector2Int gridCell)
        {
            data = buildingData;
            cell = gridCell;
            name = $"{buildingData.displayName}_{gridCell.x}_{gridCell.y}";
        }
    }
}
