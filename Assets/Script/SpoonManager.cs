using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SpoonManager : MonoBehaviour
{
    public static SpoonManager Instance { get; private set; }
    [SerializeField] GameObject spoonPrefab;
    [SerializeField] private int basePrice = 25;
    [SerializeField] private float priceMultiplier = 1.5f;
    [SerializeField] int maxSpoon = 10;
    public int currentSpoon { get; private set; } = 0;
    public event Action OnSpoonPurchased;
    private List<GameObject> spawnedSpoons = new List<GameObject>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddSpoon()
    {
        WalletManager.Instance.SpendFromWallet(GetSpoonPrice());

        if (currentSpoon >= maxSpoon)
        {
            return;
        }

        GameObject spoon = Instantiate(spoonPrefab);
        spawnedSpoons.Add(spoon);
        currentSpoon++;

        OnSpoonPurchased.Invoke();
    }

    public int GetSpoonPrice()
    {
        return Mathf.RoundToInt(
                basePrice * Mathf.Pow(priceMultiplier, spawnedSpoons.Count)
            );
    }

    public int GetMaxSpoon()
    {
        return maxSpoon;
    }

}
