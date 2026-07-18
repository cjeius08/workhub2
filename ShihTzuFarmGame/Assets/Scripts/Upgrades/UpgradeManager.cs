using ShihTzuFarm.Core;
using ShihTzuFarm.Player;
using UnityEngine;

namespace ShihTzuFarm.Upgrades
{
    public enum UpgradeType
    {
        MovementSpeed,
        BackpackCapacity,
        CollectionRange,
        ItemValue,
        FasterFarming
    }

    public class UpgradeManager : MonoBehaviour
    {
        [Header("References")]
        public PlayerController player;

        [Header("Upgrade Levels")]
        public int speedLevel;
        public int backpackLevel;
        public int rangeLevel;
        public int valueLevel;
        public int farmingLevel;

        [Header("Upgrade Effects")]
        public float speedIncrease = 0.5f;
        public int backpackIncrease = 5;
        public float rangeIncrease = 0.4f;
        public float itemValueMultiplier = 1f;
        public float respawnMultiplier = 1f;

        public int GetLevel(UpgradeType type)
        {
            switch (type)
            {
                case UpgradeType.MovementSpeed: return speedLevel;
                case UpgradeType.BackpackCapacity: return backpackLevel;
                case UpgradeType.CollectionRange: return rangeLevel;
                case UpgradeType.ItemValue: return valueLevel;
                case UpgradeType.FasterFarming: return farmingLevel;
                default: return 0;
            }
        }

        public int GetPrice(UpgradeType type)
        {
            int level = GetLevel(type);
            int basePrice = 25;
            if (type == UpgradeType.BackpackCapacity) basePrice = 35;
            if (type == UpgradeType.ItemValue) basePrice = 45;
            if (type == UpgradeType.FasterFarming) basePrice = 60;
            return Mathf.RoundToInt(basePrice * Mathf.Pow(1.55f, level));
        }

        public bool BuyUpgrade(UpgradeType type)
        {
            int price = GetPrice(type);
            if (!GameManager.Instance.SpendCoins(price))
            {
                return false;
            }

            ApplyUpgrade(type);
            GameManager.Instance.uiManager?.ShowMessage($"{GetDisplayName(type)} upgraded!");
            GameManager.Instance.uiManager?.RefreshAll();
            return true;
        }

        private void ApplyUpgrade(UpgradeType type)
        {
            switch (type)
            {
                case UpgradeType.MovementSpeed:
                    speedLevel++;
                    player?.IncreaseWalkSpeed(speedIncrease);
                    break;
                case UpgradeType.BackpackCapacity:
                    backpackLevel++;
                    GameManager.Instance.inventoryManager?.IncreaseCapacity(backpackIncrease);
                    break;
                case UpgradeType.CollectionRange:
                    rangeLevel++;
                    player?.IncreaseCollectionRange(rangeIncrease);
                    break;
                case UpgradeType.ItemValue:
                    valueLevel++;
                    itemValueMultiplier += 0.25f;
                    break;
                case UpgradeType.FasterFarming:
                    farmingLevel++;
                    respawnMultiplier = Mathf.Max(0.35f, respawnMultiplier - 0.1f);
                    break;
            }
        }

        public string GetDisplayName(UpgradeType type)
        {
            switch (type)
            {
                case UpgradeType.MovementSpeed: return "Speed";
                case UpgradeType.BackpackCapacity: return "Backpack";
                case UpgradeType.CollectionRange: return "Collection Range";
                case UpgradeType.ItemValue: return "Item Value";
                case UpgradeType.FasterFarming: return "Faster Farming";
                default: return type.ToString();
            }
        }
    }
}
