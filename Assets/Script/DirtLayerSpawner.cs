using UnityEngine;
using System.Collections.Generic;

public class DirtLayerSpawner : MonoBehaviour
{
    [SerializeField] private GameObject dirtLayerPrefab;
    [SerializeField] private Transform dirtLayerSpawnPoint;
    [SerializeField] private DirtLayerSO[] dirtLayersData;
    private int currentDirtLayerIndex = 0;
    private Color underLayerTint = new Color(0.4f, 0.4f, 0.4f, 1f);
    private int topLayerSortingOrder = 10;
    private int underLayerSortingOrder = 5;
    private GameObject currentDirtLayer;
    private GameObject underDirtLayer;
    private int layerCount = 1;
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

    public void SpawnDirtLayer()
    {
        // Spawn under dirtLayer first
        underDirtLayer = Instantiate(dirtLayerPrefab, dirtLayerSpawnPoint.position, Quaternion.identity);
        DirtLayer underLayer = underDirtLayer.GetComponent<DirtLayer>();
        underLayer.SetIsOnTopLayer(false);
        underLayer.SetSortingOrder(underLayerSortingOrder);
        underLayer.SetSpriteColor(underLayerTint);

        // Call setup function on the under layer with random items
        underLayer.Setup(dirtLayersData[currentDirtLayerIndex], PercentOfLayerDigged());

        // Spawn top dirtLayer second
        currentDirtLayer = Instantiate(dirtLayerPrefab, dirtLayerSpawnPoint.position, Quaternion.identity);
        DirtLayer topLayer = currentDirtLayer.GetComponent<DirtLayer>();
        topLayer.SetIsOnTopLayer(true);
        topLayer.SetSortingOrder(topLayerSortingOrder);

        // Call setup function on the top layer with random items
        topLayer.Setup(dirtLayersData[currentDirtLayerIndex], PercentOfLayerDigged());
    }

    public void OnDirtLayerCleared()
    {
        layerCount++;

        if (layerCount > dirtLayersData[currentDirtLayerIndex].layerCount)
        {
            currentDirtLayerIndex++;
            layerCount = 1;
        }

        bool isLastLayer = layerCount == dirtLayersData[currentDirtLayerIndex].layerCount;

        UIManager.Instance.UpdateLayerCount(layerCount);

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
        if (isLastLayer)
        {
            newUnderLayer.Setup(dirtLayersData[currentDirtLayerIndex + 1], PercentOfLayerDigged());
        }
        else
        {
            newUnderLayer.Setup(dirtLayersData[currentDirtLayerIndex], PercentOfLayerDigged()); // Or some default setup
        }
    }

    public DirtLayer GetCurrentDirtLayer()
    {
        return currentDirtLayer.GetComponent<DirtLayer>();
    }

    private float PercentOfLayerDigged()
    {
        return layerCount / (float)dirtLayersData[currentDirtLayerIndex].layerCount * 100;
    }

}
