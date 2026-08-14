using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }
    [SerializeField] private TextMeshProUGUI layerCountText;
    [SerializeField] private TextMeshProUGUI walletBalanceText;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void UpdateLayerCount(int count)
    {
        layerCountText.text = "Layer Count: " + count.ToString();
    }

    public void UpdateWalletBalance(float balance)
    {
        walletBalanceText.text = "Wallet Balance\n" + balance.ToString();
    }
}
