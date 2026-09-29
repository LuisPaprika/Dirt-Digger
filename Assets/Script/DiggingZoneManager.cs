using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class DiggingZoneManager : MonoBehaviour
{
    public static DiggingZoneManager Instance { get; private set; }
    [SerializeField] private DigZoneData[] zonesData;

    public enum DigZoneEnum
    {
        Basic,
        Double
    }

    [System.Serializable]
    public class DigZoneData
    {
        public DigZoneEnum type;
        public int currentCount;
        public int maxCount;
        public float digInterval;
        public GameObject prefab;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    public DigZoneData GetZoneData(DigZoneEnum zoneType)
    {
        foreach (var zoneData in zonesData)
        {
            if (zoneData.type == zoneType)
            {
                return zoneData;
            }
        }
        return null;
    }

    public void SetZoneCount(DigZoneEnum zoneType, int newCount)
    {
        DigZoneData zoneData = GetZoneData(zoneType);
        if (zoneData != null)
        {
            zoneData.currentCount = Mathf.Clamp(newCount, 0, zoneData.maxCount);
        }
    }

    public bool CanSpawnZone(DigZoneEnum zoneType)
    {
        DigZoneData zoneData = GetZoneData(zoneType);
        return zoneData != null && zoneData.currentCount > 0;
    }

    public void SpawnDiggingZone(DigZoneEnum zoneType)
    {
        if(!CanSpawnZone(zoneType))
        {
            return;
        }
        SetZoneCount(zoneType, GetZoneData(zoneType).currentCount - 1);
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(mousePos);
        DigZoneData zoneData = GetZoneData(zoneType);
        if (zoneData == null)
        {
            return;
        }
        GameObject diggingZone = Instantiate(zoneData.prefab, mouseWorldPos, Quaternion.identity);
        diggingZone.GetComponent<DiggingZone>().SetZoneType(zoneType);
        diggingZone.GetComponent<IDragAndDrop>().Drag();
    }
}
