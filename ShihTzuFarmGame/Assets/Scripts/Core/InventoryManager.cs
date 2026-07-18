using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ShihTzuFarm.Core
{
    public class InventoryManager : MonoBehaviour
    {
        [Header("Inventory")]
        public int maxCapacity = 10;

        private readonly Dictionary<string, int> items = new Dictionary<string, int>();

        public int CurrentCount => items.Values.Sum();
        public bool IsFull => CurrentCount >= maxCapacity;
        public IReadOnlyDictionary<string, int> Items => items;

        public bool TryAddItem(string itemName, int amount)
        {
            if (amount <= 0)
            {
                return false;
            }

            if (CurrentCount + amount > maxCapacity)
            {
                GameManager.Instance?.uiManager?.ShowMessage("Inventory Full! Sell items or upgrade backpack.");
                return false;
            }

            if (!items.ContainsKey(itemName))
            {
                items[itemName] = 0;
            }

            items[itemName] += amount;
            GameManager.Instance?.uiManager?.ShowFloatingMessage($"+{amount} {itemName}");
            GameManager.Instance?.uiManager?.RefreshAll();
            return true;
        }

        public int SellAll(float valueMultiplier)
        {
            int totalCoins = 0;
            foreach (var pair in items)
            {
                int baseValue = ResourceValueTable.GetValue(pair.Key);
                totalCoins += Mathf.RoundToInt(pair.Value * baseValue * valueMultiplier);
            }

            items.Clear();
            GameManager.Instance?.uiManager?.RefreshAll();
            return totalCoins;
        }

        public void IncreaseCapacity(int amount)
        {
            maxCapacity += Mathf.Max(1, amount);
            GameManager.Instance?.uiManager?.RefreshAll();
        }
    }

    public static class ResourceValueTable
    {
        public static int GetValue(string itemName)
        {
            switch (itemName)
            {
                case "Apple": return 2;
                case "Egg": return 3;
                case "Milk": return 5;
                case "Flower": return 4;
                case "Wood": return 3;
                case "Golden Apple": return 8;
                default: return 1;
            }
        }
    }
}
