using UnityEngine;

namespace TinyEmpire
{
    public sealed class GridManager : MonoBehaviour
    {
        [Min(1)] public int width = 12;
        [Min(1)] public int height = 12;
        [Min(0.1f)] public float cellSize = 1f;
        public Vector3 origin = Vector3.zero;

        private BuildingInstance[,] occupied;

        private void Awake()
        {
            occupied = new BuildingInstance[width, height];
        }

        public bool IsInside(Vector2Int cell) =>
            cell.x >= 0 && cell.x < width && cell.y >= 0 && cell.y < height;

        public bool IsFree(Vector2Int cell) =>
            IsInside(cell) && occupied[cell.x, cell.y] == null;

        public Vector3 CellToWorld(Vector2Int cell)
        {
            float xOffset = (width - 1) * cellSize * 0.5f;
            float zOffset = (height - 1) * cellSize * 0.5f;
            return origin + new Vector3(cell.x * cellSize - xOffset, 0f,
                cell.y * cellSize - zOffset);
        }

        public bool TryOccupy(Vector2Int cell, BuildingInstance instance)
        {
            if (!IsFree(cell) || instance == null) return false;
            occupied[cell.x, cell.y] = instance;
            return true;
        }

        public void Clear(Vector2Int cell, BuildingInstance expected)
        {
            if (IsInside(cell) && occupied[cell.x, cell.y] == expected)
                occupied[cell.x, cell.y] = null;
        }

        public Vector2Int WorldToCell(Vector3 world)
        {
            Vector3 local = world - origin;
            int x = Mathf.RoundToInt((local.x + (width - 1) * cellSize * 0.5f) / cellSize);
            int z = Mathf.RoundToInt((local.z + (height - 1) * cellSize * 0.5f) / cellSize);
            return new Vector2Int(x, z);
        }

        public void ResetOccupancy()
        {
            occupied = new BuildingInstance[width, height];
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0.25f, 0.8f, 0.55f, 0.35f);
            for (int x = 0; x < width; x++)
            for (int z = 0; z < height; z++)
            {
                Vector3 p = origin + new Vector3(
                    x * cellSize - (width - 1) * cellSize * 0.5f, 0f,
                    z * cellSize - (height - 1) * cellSize * 0.5f);
                Gizmos.DrawWireCube(p, new Vector3(cellSize, 0.02f, cellSize));
            }
        }
    }
}
