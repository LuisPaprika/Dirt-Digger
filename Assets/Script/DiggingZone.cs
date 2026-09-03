using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class DiggingZone : IDragAndDrop
{
    private Collider2D zoneCollider;
    private DirtLayer assignedDirtLayer;
    private bool isSnapped = false;
    private List<(int, int)> occupiedGrids = new List<(int, int)>();

    void Start()
    {
        zoneCollider = GetComponent<Collider2D>();

        OnDropCallback += SnapGrid;
        OnDragCallback += () => SetZoneOnDirtLayer(0);
    }

    private void SnapGrid()
    {
        assignedDirtLayer = DirtLayerSpawner.Instance.GetCurrentDirtLayer();
        (int, int) gridToSnapTo = UnitConverter.Instance.WorldToDirtGrid(transform.position, assignedDirtLayer);

        foreach (Transform child in transform)
        {
            (int, int) dirtGridPosition = UnitConverter.Instance.WorldToDirtGrid(child.position, assignedDirtLayer);
            if (!assignedDirtLayer.IsDirt(dirtGridPosition) || assignedDirtLayer.IsGridOccupiedByZone(dirtGridPosition))
            {
                isSnapped = false;
                Debug.Log("Cannot place digging zone here. Either not dirt or already occupied.");
                Destroy(gameObject);
                return;
            }
            occupiedGrids.Add(dirtGridPosition);
        }

        zoneCollider.enabled = false; // Disable the collider to prevent further dragging

        transform.position = UnitConverter.Instance.DirtGridToWorld(gridToSnapTo, assignedDirtLayer);
        SetZoneOnDirtLayer(1);
        StartCoroutine(StartDigging());
    }

    private void SetZoneOnDirtLayer(int value)
    {
        if (value == 0 && !isSnapped)
        {
            return;
        }

        foreach (Transform child in transform)
        {
            (int, int) dirtGridPosition = UnitConverter.Instance.WorldToDirtGrid(child.position, assignedDirtLayer);
            assignedDirtLayer.SetZoneGrid(dirtGridPosition, value);
        }

        if (value == 0)
        {
            isSnapped = false;
        }
        else
        {
            isSnapped = true;
            SetCanDrag(false);
        }
    }

    private IEnumerator StartDigging()
    {
        var grids = new List<(int, int)>(occupiedGrids);

        foreach ((int, int) grid in grids)
        {
            while (assignedDirtLayer.IsDirt(grid))
            {
                yield return new WaitForSeconds(0.5f);
                assignedDirtLayer.DamageDirt(grid);
            }
        }
        Debug.Log("Digging zone cleared!");
        Destroy(gameObject);
    }


}


