using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UpgradeButton : MonoBehaviour
{
    [SerializeField] private UpgradesManager.UpgradeType upgradeTypeToBuy;
    [SerializeField] private TMP_Text upgradeLevelText;
    [SerializeField] private TMP_Text buttonTitleText;
    [SerializeField] private TMP_Text costText;
    private UpgradesManager.UpgradeData upgradeData;

    void Start()
    {
        upgradeData = UpgradesManager.Instance.GetUpgradeData(upgradeTypeToBuy);
        UpdateButtonText();
    }

    void Update()
    {
        UpdateButtonText();
        if (!UpgradesManager.Instance.CanBuyUpgrade(upgradeTypeToBuy))
        {
            gameObject.GetComponent<Button>().interactable = false;
        }
        else
        {
            gameObject.GetComponent<Button>().interactable = true;
        }
    }
    public void BuyUpgrade()
    {
        if (!UpgradesManager.Instance.CanBuyUpgrade(upgradeTypeToBuy))
        {
            return;
        }
        UpgradesManager.Instance.BuyUpgrade(upgradeTypeToBuy);
    }

    private void UpdateButtonText()
    {
        if(upgradeLevelText == null || buttonTitleText == null || upgradeData == null)
        {
            return;
        }
        costText.text = $"{upgradeData.cost}";
        upgradeLevelText.text = $"Level: {upgradeData.currentLevel} / {upgradeData.maxLevel}";
        buttonTitleText.text = upgradeTypeToBuy.ToString();
    }
}
