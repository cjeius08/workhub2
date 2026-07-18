using ShihTzuFarm.Core;
using UnityEngine;

namespace ShihTzuFarm.Zones
{
    [RequireComponent(typeof(Collider))]
    public class UnlockArea : MonoBehaviour
    {
        public string areaName = "Apple Garden";
        public int unlockCost = 100;
        public GameObject lockedVisual;
        public GameObject areaContent;

        private bool playerInRange;
        private bool unlocked;

        private void Awake()
        {
            GetComponent<Collider>().isTrigger = true;
            if (areaContent != null)
            {
                areaContent.SetActive(false);
            }
        }

        private void Update()
        {
            if (playerInRange && !unlocked && Input.GetKeyDown(KeyCode.E))
            {
                TryUnlock();
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player") || unlocked)
            {
                return;
            }

            playerInRange = true;
            GameManager.Instance?.uiManager?.ShowMessage($"Press E to unlock {areaName} for {unlockCost} coins.");
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                playerInRange = false;
            }
        }

        private void TryUnlock()
        {
            if (!GameManager.Instance.SpendCoins(unlockCost))
            {
                return;
            }

            unlocked = true;
            if (lockedVisual != null)
            {
                lockedVisual.SetActive(false);
            }

            if (areaContent != null)
            {
                areaContent.SetActive(true);
            }

            GameManager.Instance.uiManager?.ShowMessage($"{areaName} unlocked!");
        }
    }
}
