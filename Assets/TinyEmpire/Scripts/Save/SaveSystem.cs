using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace TinyEmpire
{
    [Serializable] public sealed class SavedBuilding
    {
        public string buildingId;
        public int x, z;
    }

    [Serializable] public sealed class CitySaveData
    {
        public int version = 1;
        public int coins;
        public List<SavedBuilding> buildings = new List<SavedBuilding>();
    }

    public sealed class SaveSystem : MonoBehaviour
    {
        public EconomySystem economy;
        public GridManager grid;
        public BuildingData[] buildingCatalog;

        private string SavePath => Path.Combine(Application.persistentDataPath, "tiny_empire_save.json");

        public void Save()
        {
            CitySaveData data = new CitySaveData { coins = economy != null ? economy.Coins : 0 };
            foreach (var b in FindObjectsByType<BuildingInstance>(FindObjectsSortMode.None))
                if (b.data != null)
                    data.buildings.Add(new SavedBuilding { buildingId = b.data.buildingId, x = b.cell.x, z = b.cell.y });

            File.WriteAllText(SavePath, JsonUtility.ToJson(data, true));
            Debug.Log($"Tiny Empire saved: {SavePath}");
        }

        public bool Load()
        {
            if (!File.Exists(SavePath)) return false;
            CitySaveData data = JsonUtility.FromJson<CitySaveData>(File.ReadAllText(SavePath));
            if (data == null || data.version != 1) return false;

            foreach (var old in FindObjectsByType<BuildingInstance>(FindObjectsSortMode.None))
                Destroy(old.gameObject);

            // GridManager occupancy is reset by rebuilding the grid; easiest for MVP is
            // to expose ResetOccupancy() and call it here before placing saved buildings.
            grid.ResetOccupancy();

            if (economy != null) economy.SetCoins(data.coins);
            foreach (var saved in data.buildings)
            {
                BuildingData definition = Array.Find(buildingCatalog,
                    item => item != null && item.buildingId == saved.buildingId);
                if (definition == null || !grid.IsFree(new Vector2Int(saved.x, saved.z))) continue;
                GameObject go = Instantiate(definition.prefab, grid.CellToWorld(new Vector2Int(saved.x, saved.z)), Quaternion.identity);
                var instance = go.GetComponent<BuildingInstance>();
                if (instance == null) instance = go.AddComponent<BuildingInstance>();
                instance.Initialize(definition, new Vector2Int(saved.x, saved.z));
                grid.TryOccupy(instance.cell, instance);
            }
            return true;
        }
    }
}
