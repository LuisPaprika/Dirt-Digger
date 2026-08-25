using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SpoonButton : MonoBehaviour
{
    private Button buttonObject;
    [SerializeField] TextMeshProUGUI priceText;
    [SerializeField] TextMeshProUGUI countText;

    void Start()
    {
        SpoonManager.Instance.OnSpoonPurchased += UpdateButtonText;

        UpdateButtonText();
        buttonObject = GetComponent<Button>();
    }

    void Update()
    {
        if (!WalletManager.Instance.CanBuy(SpoonManager.Instance.GetSpoonPrice()) ||
        SpoonManager.Instance.currentSpoon >= SpoonManager.Instance.GetMaxSpoon())
        {
            buttonObject.interactable = false;
        }
        else
        {
            buttonObject.interactable = true;
        }
    }

    private void UpdateButtonText()
    {
        priceText.text = SpoonManager.Instance.GetSpoonPrice().ToString();
        countText.text = SpoonManager.Instance.currentSpoon.ToString() + " / " + SpoonManager.Instance.GetMaxSpoon().ToString();
    }
}
