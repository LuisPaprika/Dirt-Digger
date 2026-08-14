using UnityEngine;

[CreateAssetMenu(
    fileName = "DirtLayerSO",
    menuName = "Scriptable Objects/DirtLayerSO"
)]
public class DirtLayerSO : ScriptableObject
{
    public Sprite dirtLayerSprite;

    public int gridHealth;
    public int gridWidth;
    public int gridHeight;

    [Header("How many physical DirtLayers use this data")]
    public int layerCount;

    public int valueForEachGrid;

    [Header("Level Configuration")]
    public DirtLevel[] levels;
}

[System.Serializable]
public class DirtLevel
{
    [Header("Level")]
    public string levelName;

    [Range(0f, 100f)]
    public float layerPercentage;

    [Header("Item Spawning")]
    [Range(0f, 100f)]
    public float itemSpawnPercentage;

    public int maxItemCount;

    public HiddenItemData[] possibleItems;
}