using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public void BuySpoon()
    {
        WalletManager.Instance.SpendFromWallet(SpoonManager.Instance.GetSpoonPrice());
    }
}
