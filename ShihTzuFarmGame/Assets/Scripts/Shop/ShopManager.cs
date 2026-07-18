using ShihTzuFarm.Core;
using ShihTzuFarm.Upgrades;
using UnityEngine;

namespace ShihTzuFarm.Shop
{
    [RequireComponent(typeof(Collider))]
    public class ShopManager : MonoBehaviour
    {
        public UpgradeManager upgradeManager;
        public bool playerInRange;

        private void Awake()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        private void Update()
        {
            if (playerInRange && Input.GetKeyDown(KeyCode.E))
            {
                GameManager.Instance?.uiManager?.ToggleShop(true);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player"))
            {
                return;
            }

            playerInRange = true;
            GameManager.Instance?.uiManager?.ShowMessage("Press E to open the upgrade shop.");
        }

        private void OnTriggerExit(Collider other)
        {
            if (!other.CompareTag("Player"))
            {
                return;
            }

            playerInRange = false;
            GameManager.Instance?.uiManager?.ToggleShop(false);
        }

        public void BuySpeed() => upgradeManager?.BuyUpgrade(UpgradeType.MovementSpeed);
        public void BuyBackpack() => upgradeManager?.BuyUpgrade(UpgradeType.BackpackCapacity);
        public void BuyRange() => upgradeManager?.BuyUpgrade(UpgradeType.CollectionRange);
        public void BuyValue() => upgradeManager?.BuyUpgrade(UpgradeType.ItemValue);
        public void BuyFarming() => upgradeManager?.BuyUpgrade(UpgradeType.FasterFarming);
    }
}
