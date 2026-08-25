using UnityEngine;

public class WalletManager : MonoBehaviour
{
    public static WalletManager Instance { get; private set; }
    public int walletBalance { get; private set; }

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

    public void AddToWallet(int amount)
    {
        walletBalance += amount;
        OnWalletBalanceChanged();
    }

    public void SpendFromWallet(int amount)
    {
        if (walletBalance >= amount)
        {
            walletBalance -= amount;
            OnWalletBalanceChanged();
        }
        else
        {
            Debug.Log("Not enough balance to spend " + amount + ". Current balance: " + walletBalance);
        }
    }

    public bool CanBuy(float price)
    {
        return walletBalance >= price;
    }

    private void OnWalletBalanceChanged()
    {
        UIManager.Instance.UpdateWalletBalance(walletBalance);
    }
}
