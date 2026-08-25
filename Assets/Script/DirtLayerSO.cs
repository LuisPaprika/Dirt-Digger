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

    [Range(0, 100)]
    public float itemSpawnPercentage;
    public int guaranteedItemCount;

    public int maxItemCount;

    public HiddenItemData[] possibleItems;
}
