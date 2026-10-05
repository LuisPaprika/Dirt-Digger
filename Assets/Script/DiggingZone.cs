using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Collections;

public class DiggingZone : IDragAndDrop
{
    private DiggingZoneManager.DigZoneEnum zoneType;
    private DiggingZoneManager.DigZoneData zoneData;
    private Collider2D zoneCollider;
    private DirtLayer assignedDirtLayer;
    private bool isSnapped = false;
    private List<(int, int)> occupiedGrids = new List<(int, int)>();
    private List<(int, int)> hoveringGrids = new List<(int, int)>();


    void Start()
    {
        zoneCollider = GetComponent<Collider2D>();
        assignedDirtLayer = DirtLayerSpawner.Instance.GetCurrentDirtLayer();

        OnDropCallback += SnapGrid;
        OnDragCallback += () => SetZoneOnDirtLayer(0);
    }

    void Update()
    {
        if (isDragged)
        {
            UpdatePosition();
            SetDigZoneOverlay();
        }
        else
        {
            ClearHoveringGrids();
        }
    }

    public void SetZoneType(DiggingZoneManager.DigZoneEnum type)
    {
        zoneType = type;
        zoneData = DiggingZoneManager.Instance.GetZoneData(zoneType);
    }

    private void ClearHoveringGrids()
    {
        foreach ((int, int) grid in hoveringGrids)
        {
            assignedDirtLayer.SetZoneOverlayGrid(grid, 0);
        }
        hoveringGrids.Clear();
    }

    private void SetDigZoneOverlay()
    {
        foreach (Transform child in transform)
        {
            (int, int) dirtGridPosition = UnitConverter.Instance.WorldToDirtGrid(child.position, assignedDirtLayer);
            if (!assignedDirtLayer.IsDirt(dirtGridPosition) || assignedDirtLayer.IsGridOccupiedByZone(dirtGridPosition))
            {
                ClearHoveringGrids();
                return;
            }

            if (hoveringGrids.Contains(dirtGridPosition))
            {
                continue;
            }
            hoveringGrids.Add(dirtGridPosition);
            assignedDirtLayer.SetZoneOverlayGrid(dirtGridPosition, 1);
        }

        if (hoveringGrids.Count != transform.childCount)
        {
            ClearHoveringGrids();
        }
    }

    private void SnapGrid()
    {
        occupiedGrids.Clear();
        ClearHoveringGrids();
        assignedDirtLayer = DirtLayerSpawner.Instance.GetCurrentDirtLayer();
        (int, int) gridToSnapTo = UnitConverter.Instance.WorldToDirtGrid(transform.position, assignedDirtLayer);

        foreach (Transform child in transform)
        {
            (int, int) dirtGridPosition = UnitConverter.Instance.WorldToDirtGrid(child.position, assignedDirtLayer);
            if (occupiedGrids.Contains(dirtGridPosition))
            {
                continue;
            }
            occupiedGrids.Add(dirtGridPosition);
        }

        if (occupiedGrids.Count != transform.childCount)
        {
            DiggingZoneManager.Instance.SetZoneCount(zoneType, zoneData.currentCount + 1);
            Destroy(gameObject);
            return;
        }

        foreach ((int, int) grid in occupiedGrids)
        {
            if (!assignedDirtLayer.IsDirt(grid) || assignedDirtLayer.IsGridOccupiedByZone(grid))
            {
                DiggingZoneManager.Instance.SetZoneCount(zoneType, zoneData.currentCount + 1);
                Destroy(gameObject);
                return;
            }
        }

        zoneCollider.enabled = false; // Disable the collider to prevent further dragging

        transform.position = UnitConverter.Instance.DirtGridToWorld(gridToSnapTo, assignedDirtLayer);
        SetDigZoneOverlay();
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
                yield return new WaitForSeconds(zoneData.digInterval);
                assignedDirtLayer.DamageDirt(grid, zoneData.damage);
            }
            if(zoneType == DiggingZoneManager.DigZoneEnum.Double)
            {
                if(Random.value < 0.15f)
                {
                    Debug.Log("Double Digging Zone: Added 1 to wallet");
                    WalletManager.Instance.AddToWallet(1);
                }
            }
        }
        DiggingZoneManager.Instance.SetZoneCount(zoneType, zoneData.currentCount + 1);
        Destroy(gameObject);
    }


}


