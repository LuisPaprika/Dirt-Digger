using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class DiggingZone : IDragAndDrop
{
    private List<(int, int)> occupiedGrids = new List<(int, int)>();

    void Start()
    {
        occupiedGrids.Append((0, 0));
        occupiedGrids.Append((0, 1));
        occupiedGrids.Append((1, 0));
        occupiedGrids.Append((1, 1));

        onDropCallback += SnapGrid;
    }

    private void SnapGrid()
    {
        Vector2 currentPosition = transform.position;
        DirtLayer currentDirtLayer = DirtLayerSpawner.Instance.GetCurrentDirtLayer();
        (int, int) closestGridPosition = UnitConverter.Instance.WorldToDirtGrid(currentPosition, currentDirtLayer);

        foreach ((int, int) occupiedGrid in occupiedGrids)
        {
            (int, int) snappedGridPosition = (closestGridPosition.Item1 + occupiedGrid.Item1, closestGridPosition.Item2 + occupiedGrid.Item2);
            if (currentDirtLayer.IsGridOccupiedByZone(snappedGridPosition))
            {
                return;
            }
        }

        transform.position = UnitConverter.Instance.DirtGridToWorld(closestGridPosition, currentDirtLayer.GetDirtGridSize(), currentDirtLayer);
    }
}


