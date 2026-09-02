using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class DiggingZone : IDragAndDrop
{
    private Transform pickupPosition;
    private bool isSnapped = false;
    private List<Worker> workersInZone = new List<Worker>();

    void Start()
    {
        OnDropCallback += SnapGrid;
        OnDragCallback += () => SetZoneOnDirtLayer(0);
    }

    private void SnapGrid()
    {
        DirtLayer currentDirtLayer = DirtLayerSpawner.Instance.GetCurrentDirtLayer();
        (int, int) gridToSnapTo = UnitConverter.Instance.WorldToDirtGrid(transform.position, currentDirtLayer);

        foreach (Transform child in transform)
        {
            Vector2 shapePosition = child.position;
            (int, int) dirtGridPosition = UnitConverter.Instance.WorldToDirtGrid(shapePosition, currentDirtLayer);
            if (currentDirtLayer.IsGridOutOfBounds(dirtGridPosition) || currentDirtLayer.IsGridOccupiedByZone(dirtGridPosition))
            {
                isSnapped = false;
                return;
            }
        }

        transform.position = UnitConverter.Instance.DirtGridToWorld(gridToSnapTo, currentDirtLayer);
        SetZoneOnDirtLayer(1);
    }

    private void SetZoneOnDirtLayer(int value)
    {
        if (value == 0 && !isSnapped)
        {
            return;
        }

        DirtLayer currentDirtLayer = DirtLayerSpawner.Instance.GetCurrentDirtLayer();
        foreach (Transform child in transform)
        {
            Vector2 shapePosition = child.position;
            (int, int) dirtGridPosition = UnitConverter.Instance.WorldToDirtGrid(shapePosition, currentDirtLayer);
            currentDirtLayer.SetZoneGrid(dirtGridPosition, value);
        }

        if (value == 0)
        {
            isSnapped = false;
        }
        else
        {
            isSnapped = true;
        }
    }


}


