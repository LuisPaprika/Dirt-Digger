using System.Collections;
using UnityEngine;

public class Spoon : MonoBehaviour
{
    private float digInterval = 0.5f;
    private DirtLayer targettedDirtLayer;
    private (int, int) targettedGrid;

    void Awake()
    {
        StartDigging();
    }
    private void StartDigging()
    {
        StartCoroutine(DiggingDirt());
    }

    private IEnumerator DiggingDirt()
    {
        yield return new WaitForSeconds(digInterval);

        targettedDirtLayer = DirtLayerSpawner.Instance.GetCurrentDirtLayer();
        targettedGrid = targettedDirtLayer.GetRandomDirtGrid();

        while (targettedDirtLayer == null || !targettedDirtLayer.IsDirt(targettedGrid))
        {
            targettedDirtLayer = DirtLayerSpawner.Instance.GetCurrentDirtLayer();
            targettedGrid = targettedDirtLayer.GetRandomDirtGrid();
        }

        targettedDirtLayer.DamageDirt(targettedGrid);
        // Debug.Log("Digged " + targettedGrid);

        StartCoroutine(DiggingDirt());
    }
}
