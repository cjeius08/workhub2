using UnityEngine;
using ShihTzuFarm.Upgrades;

namespace ShihTzuFarm.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Managers")]
        public InventoryManager inventoryManager;
        public UpgradeManager upgradeManager;
        public UIManager uiManager;

        [Header("Economy")]
        public int startingCoins = 0;
        public int Coins { get; private set; }
        public bool IsPaused { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            Coins = startingCoins;
        }

        private void Start()
        {
            uiManager?.RefreshAll();
            uiManager?.ShowObjective("Collect goods, sell them, then buy upgrades!");
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                TogglePause();
            }
        }

        public void AddCoins(int amount)
        {
            Coins += Mathf.Max(0, amount);
            uiManager?.ShowFloatingMessage($"+{amount} Coins");
            uiManager?.RefreshAll();
        }

        public bool SpendCoins(int amount)
        {
            if (Coins < amount)
            {
                uiManager?.ShowMessage("Not enough coins.");
                return false;
            }

            Coins -= amount;
            uiManager?.RefreshAll();
            return true;
        }

        public void TogglePause()
        {
            IsPaused = !IsPaused;
            Time.timeScale = IsPaused ? 0f : 1f;
            uiManager?.SetPauseVisible(IsPaused);
        }
    }
}
