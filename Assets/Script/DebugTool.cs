using UnityEngine;

public class DebugTool : MonoBehaviour
{
    public void ClearCurrentDirtLayer()
    {
        DirtLayer currentLayer = DirtLayerSpawner.Instance.GetCurrentDirtLayer();
        if (currentLayer != null)
        {
            currentLayer.ClickAllDirt();
        }
    }
}