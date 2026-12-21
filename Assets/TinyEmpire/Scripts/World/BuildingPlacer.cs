using UnityEngine;

namespace TinyEmpire
{
    public sealed class BuildingPlacer : MonoBehaviour
    {
        public GridManager grid;
        public EconomySystem economy;
        public BuildingData selectedBuilding;

        public bool TryPlaceAt(Vector2Int cell)
        {
            if (grid == null || economy == null || selectedBuilding == null ||
                selectedBuilding.prefab == null || !grid.IsFree(cell))
                return false;

            if (!economy.TrySpend(selectedBuilding.buildCost)) return false;

            Vector3 position = grid.CellToWorld(cell);
            GameObject go = Instantiate(selectedBuilding.prefab, position, Quaternion.identity);
            BuildingInstance instance = go.GetComponent<BuildingInstance>();
            if (instance == null) instance = go.AddComponent<BuildingInstance>();
            instance.Initialize(selectedBuilding, cell);

            if (!grid.TryOccupy(cell, instance))
            {
                Destroy(go);
                economy.AddCoins(selectedBuilding.buildCost);
                return false;
            }
            return true;
        }

        // Hook this up to a touch/click input controller or UI.
        public bool TryPlaceAtWorld(Vector3 worldPosition) =>
            TryPlaceAt(grid.WorldToCell(worldPosition));
    }
}
