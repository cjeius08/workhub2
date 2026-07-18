using System.Text;
using ShihTzuFarm.Core;
using ShihTzuFarm.Upgrades;
using UnityEngine;
using UnityEngine.UI;

namespace ShihTzuFarm.Core
{
    public class UIManager : MonoBehaviour
    {
        [Header("HUD Text")]
        public Text coinText;
        public Text inventoryText;
        public Text goodsText;
        public Text messageText;
        public Text objectiveText;
        public Text floatingText;

        [Header("Panels")]
        public GameObject shopPanel;
        public GameObject pausePanel;

        [Header("Shop")]
        public UpgradeManager upgradeManager;
        public Text speedButtonText;
        public Text backpackButtonText;
        public Text rangeButtonText;
        public Text valueButtonText;
        public Text farmingButtonText;

        private float messageTimer;
        private float floatingTimer;

        private void Update()
        {
            TickTemporaryText(messageText, ref messageTimer);
            TickTemporaryText(floatingText, ref floatingTimer);
        }

        public void RefreshAll()
        {
            GameManager game = GameManager.Instance;
            if (game == null)
            {
                return;
            }

            if (coinText != null)
            {
                coinText.text = $"Coins: {game.Coins}";
            }

            InventoryManager inventory = game.inventoryManager;
            if (inventory != null)
            {
                if (inventoryText != null)
                {
                    inventoryText.text = $"Backpack: {inventory.CurrentCount}/{inventory.maxCapacity}";
                }

                if (goodsText != null)
                {
                    StringBuilder builder = new StringBuilder();
                    foreach (var item in inventory.Items)
                    {
                        builder.AppendLine($"{item.Key}: {item.Value}");
                    }

                    goodsText.text = builder.Length > 0 ? builder.ToString() : "Goods: none";
                }
            }

            RefreshShop();
        }

        public void RefreshShop()
        {
            if (upgradeManager == null)
            {
                return;
            }

            SetUpgradeText(speedButtonText, UpgradeType.MovementSpeed);
            SetUpgradeText(backpackButtonText, UpgradeType.BackpackCapacity);
            SetUpgradeText(rangeButtonText, UpgradeType.CollectionRange);
            SetUpgradeText(valueButtonText, UpgradeType.ItemValue);
            SetUpgradeText(farmingButtonText, UpgradeType.FasterFarming);
        }

        public void ShowMessage(string message, float seconds = 2.5f)
        {
            if (messageText == null)
            {
                return;
            }

            messageText.text = message;
            messageText.gameObject.SetActive(true);
            messageTimer = seconds;
        }

        public void ShowFloatingMessage(string message, float seconds = 1.2f)
        {
            if (floatingText == null)
            {
                return;
            }

            floatingText.text = message;
            floatingText.gameObject.SetActive(true);
            floatingTimer = seconds;
        }

        public void ShowObjective(string objective)
        {
            if (objectiveText != null)
            {
                objectiveText.text = objective;
            }
        }

        public void ToggleShop(bool visible)
        {
            if (shopPanel != null)
            {
                shopPanel.SetActive(visible);
            }
        }

        public void SetPauseVisible(bool visible)
        {
            if (pausePanel != null)
            {
                pausePanel.SetActive(visible);
            }
        }

        private void SetUpgradeText(Text target, UpgradeType type)
        {
            if (target == null)
            {
                return;
            }

            string name = upgradeManager.GetDisplayName(type);
            int level = upgradeManager.GetLevel(type);
            int price = upgradeManager.GetPrice(type);
            target.text = $"{name} Lv.{level}\n{price} coins";
        }

        private void TickTemporaryText(Text text, ref float timer)
        {
            if (text == null || !text.gameObject.activeSelf || timer <= 0f)
            {
                return;
            }

            timer -= Time.unscaledDeltaTime;
            if (timer <= 0f)
            {
                text.gameObject.SetActive(false);
            }
        }
    }
}
