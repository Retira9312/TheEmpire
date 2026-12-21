using System;
using System.Collections;
using UnityEngine;

namespace TinyEmpire
{
    public sealed class EconomySystem : MonoBehaviour
    {
        [Min(0)] public int startingCoins = 150;
        [Min(0.1f)] public float tickSeconds = 5f;
        public int Coins { get; private set; }
        public event Action<int> CoinsChanged;

        private void Awake() => Coins = startingCoins;

        private IEnumerator Start()
        {
            var wait = new WaitForSeconds(tickSeconds);
            while (true)
            {
                yield return wait;
                int income = 0;
                foreach (var building in FindObjectsByType<BuildingInstance>(FindObjectsSortMode.None))
                    if (building.data != null) income += building.data.incomePerTick;
                AddCoins(income);
            }
        }

        public bool TrySpend(int amount)
        {
            if (amount < 0 || Coins < amount) return false;
            Coins -= amount;
            CoinsChanged?.Invoke(Coins);
            return true;
        }

        public void AddCoins(int amount)
        {
            Coins = Mathf.Max(0, Coins + amount);
            CoinsChanged?.Invoke(Coins);
        }

        public void SetCoins(int amount)
        {
            Coins = Mathf.Max(0, amount);
            CoinsChanged?.Invoke(Coins);
        }
    }
}
