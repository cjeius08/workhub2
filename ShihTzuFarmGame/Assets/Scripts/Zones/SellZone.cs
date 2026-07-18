using ShihTzuFarm.Core;
using ShihTzuFarm.Upgrades;
using UnityEngine;

namespace ShihTzuFarm.Zones
{
    [RequireComponent(typeof(Collider))]
    public class SellZone : MonoBehaviour
    {
        public AudioClip sellSound;

        private AudioSource audioSource;

        private void Awake()
        {
            GetComponent<Collider>().isTrigger = true;
            audioSource = FindObjectOfType<AudioSource>();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player"))
            {
                return;
            }

            InventoryManager inventory = GameManager.Instance?.inventoryManager;
            UpgradeManager upgrades = GameManager.Instance?.upgradeManager;
            if (inventory == null || inventory.CurrentCount <= 0)
            {
                GameManager.Instance?.uiManager?.ShowMessage("Backpack is empty. Collect goods first!");
                return;
            }

            float valueMultiplier = upgrades != null ? upgrades.itemValueMultiplier : 1f;
            int coins = inventory.SellAll(valueMultiplier);
            GameManager.Instance?.AddCoins(coins);

            if (sellSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(sellSound);
            }
        }
    }
}
