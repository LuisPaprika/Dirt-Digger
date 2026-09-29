using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UpgradeButton : MonoBehaviour
{
    [SerializeField] private UpgradesManager.UpgradeType upgradeTypeToBuy;
    [SerializeField] private TMP_Text upgradeLevelText;
    [SerializeField] private TMP_Text buttonTitleText;

    void Update()
    {
        UpdateButtonText();
        if(!UpgradesManager.Instance.CanBuyUpgrade(upgradeTypeToBuy))
        {
            gameObject.GetComponent<Button>().enabled = false;
        }
        else
        {
            gameObject.GetComponent<Button>().enabled = true;
        }
    }
    public void Upgrade()
    {
        UpgradesManager.Instance.BuyUpgrade(upgradeTypeToBuy);
    }

    private void UpdateButtonText()
    {
        
    }
}
