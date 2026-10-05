using UnityEngine;
using System.Collections.Generic;

public class UpgradesManager : MonoBehaviour
{
    public static UpgradesManager Instance { get; private set; }
    public static event System.Action<UpgradeType> OnUpgradePurchased;
    public enum UpgradeType
    {
        DMGClick,
        MaxBaseDigZone,
        DMGBaseDigZone,
        TimeBaseDigZone,
        MaxDoubleDigZone,
        DMGDoubleDigZone,
        TimeDoubleDigZone,
        MoneyOnLayerCleared
    }

    [System.Serializable]
    public class UpgradeData
    {
        public UpgradeType type;
        public int currentLevel;
        public int maxLevel;
        public int cost;
    }

    [SerializeField] private List<UpgradeData> upgrades;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    public void BuyUpgrade(UpgradeType upgradeType)
    {
        UpgradeData upgradeData = upgrades.Find(u => u.type == upgradeType);
        if (CanBuyUpgrade(upgradeType))
        {
            WalletManager.Instance.SpendFromWallet(upgradeData.cost);
            upgradeData.currentLevel = Mathf.Clamp(upgradeData.currentLevel + 1, 0, upgradeData.maxLevel);
            upgradeData.cost = UpdateUpgradeCost(upgradeData);

            OnUpgradePurchased?.Invoke(upgradeType);
        }
    }

    public UpgradeData GetUpgradeData(UpgradeType upgradeType)
    {
        return upgrades.Find(u => u.type == upgradeType);
    }

    public bool CanBuyUpgrade(UpgradeType upgradeType)
    {
        UpgradeData upgradeData = upgrades.Find(u => u.type == upgradeType);
        if (upgradeData != null)
        {
            return upgradeData.currentLevel < upgradeData.maxLevel && WalletManager.Instance.walletBalance >= upgradeData.cost;
        }
        return false;
    }

    public int GetCurrentUpgradeLevel(UpgradeType upgradeType)
    {
        UpgradeData upgradeData = upgrades.Find(u => u.type == upgradeType);
        return upgradeData != null ? upgradeData.currentLevel : 0;
    }

    private int UpdateUpgradeCost(UpgradeData upgradeData)
    {
        return Mathf.RoundToInt(upgradeData.cost * Mathf.Pow(1.5f, upgradeData.currentLevel));
    }
}
