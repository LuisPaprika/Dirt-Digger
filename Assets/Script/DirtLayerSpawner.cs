using UnityEngine;
using System.Collections.Generic;

public class DirtLayerSpawner : MonoBehaviour
{
    [SerializeField] private GameObject dirtLayerPrefab;
    [SerializeField] private Transform dirtLayerSpawnPoint;
    [SerializeField] private HiddenItemData[] itemData;
    [SerializeField] private int randomItemCount = 5;
    [SerializeField] private Color underLayerTint = new Color(0.2f, 0.2f, 0.2f, 1f);
    [SerializeField] private int topLayerSortingOrder = 10;
    [SerializeField] private int underLayerSortingOrder = 5;
    private GameObject currentDirtLayer;
    private GameObject underDirtLayer;
    public static DirtLayerSpawner Instance { get; private set; }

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

    void Start()
    {
        SpawnDirtLayer();
    }

    private List<HiddenItemData> GetRandomItems()
    {
        List<HiddenItemData> randomItems = new List<HiddenItemData>();

        if (itemData.Length == 0)
            return randomItems;

        int count = Mathf.Min(randomItemCount, itemData.Length);
        List<int> usedIndices = new List<int>();

        for (int i = 0; i < count; i++)
        {
            int randomIndex;
            do
            {
                randomIndex = Random.Range(0, itemData.Length);
            } while (usedIndices.Contains(randomIndex));

            usedIndices.Add(randomIndex);
            randomItems.Add(itemData[randomIndex]);
        }

        return randomItems;
    }

    public void SpawnDirtLayer()
    {
        // Spawn under dirtLayer first
        underDirtLayer = Instantiate(dirtLayerPrefab, dirtLayerSpawnPoint.position, Quaternion.identity);
        DirtLayer underLayer = underDirtLayer.GetComponent<DirtLayer>();
        underLayer.SetIsOnTopLayer(false);
        underLayer.SetSortingOrder(underLayerSortingOrder);
        underLayer.SetSpriteColor(underLayerTint);

        // Call setup function on the under layer with random items
        underLayer.Setup((15, 10), GetRandomItems());

        // Spawn top dirtLayer second
        currentDirtLayer = Instantiate(dirtLayerPrefab, dirtLayerSpawnPoint.position, Quaternion.identity);
        DirtLayer topLayer = currentDirtLayer.GetComponent<DirtLayer>();
        topLayer.SetIsOnTopLayer(true);
        topLayer.SetSortingOrder(topLayerSortingOrder);

        // Call setup function on the top layer with random items
        topLayer.Setup((15, 10), GetRandomItems());
    }

    public void OnDirtLayerCleared()
    {
        // Destroy the current top layer
        Destroy(currentDirtLayer);

        // Update the old under layer to become the new top layer
        DirtLayer previousUnderLayer = underDirtLayer.GetComponent<DirtLayer>();
        previousUnderLayer.SetIsOnTopLayer(true);
        previousUnderLayer.SetSortingOrder(topLayerSortingOrder);
        previousUnderLayer.SetSpriteColor(Color.white); // Untint it
        currentDirtLayer = underDirtLayer;

        // Spawn new under dirtLayer
        underDirtLayer = Instantiate(dirtLayerPrefab, dirtLayerSpawnPoint.position, Quaternion.identity);
        DirtLayer newUnderLayer = underDirtLayer.GetComponent<DirtLayer>();
        newUnderLayer.SetIsOnTopLayer(false);
        newUnderLayer.SetSortingOrder(underLayerSortingOrder);
        newUnderLayer.SetSpriteColor(underLayerTint);

        // Call setup function on the new under layer with random items
        newUnderLayer.Setup((15, 10), GetRandomItems());
    }

    public DirtLayer GetCurrentDirtLayer()
    {
        return currentDirtLayer.GetComponent<DirtLayer>();
    }

}
