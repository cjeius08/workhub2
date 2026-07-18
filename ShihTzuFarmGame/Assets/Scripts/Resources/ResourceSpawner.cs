using System.Collections;
using ShihTzuFarm.Core;
using UnityEngine;

namespace ShihTzuFarm.Resources
{
    public class ResourceSpawner : MonoBehaviour
    {
        public GameObject collectiblePrefab;
        public string itemName = "Apple";
        public int amount = 1;
        public float respawnSeconds = 4f;
        public bool spawnOnStart = true;

        private GameObject activeItem;

        private void Start()
        {
            if (spawnOnStart)
            {
                Spawn();
            }
        }

        public void Spawn()
        {
            if (collectiblePrefab == null || activeItem != null)
            {
                return;
            }

            activeItem = Instantiate(collectiblePrefab, transform.position, Quaternion.identity);
            activeItem.name = $"{itemName} Collectible";

            CollectibleItem collectible = activeItem.GetComponent<CollectibleItem>();
            if (collectible != null)
            {
                collectible.itemName = itemName;
                collectible.amount = amount;
                collectible.SetSpawner(this);
            }
        }

        public void NotifyCollected(GameObject collectedItem)
        {
            if (activeItem == collectedItem)
            {
                Destroy(activeItem);
                activeItem = null;
                StartCoroutine(RespawnRoutine());
            }
        }

        private IEnumerator RespawnRoutine()
        {
            float multiplier = GameManager.Instance != null && GameManager.Instance.upgradeManager != null
                ? GameManager.Instance.upgradeManager.respawnMultiplier
                : 1f;
            yield return new WaitForSeconds(respawnSeconds * multiplier);
            Spawn();
        }
    }
}
