using UnityEngine;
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
        public int damage;
        public GameObject prefab;
    }

    void Awake()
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

    void Start()
    {
        UpgradesManager.OnUpgradePurchased += OnUpgradePurchased;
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

    private void OnUpgradePurchased(UpgradesManager.UpgradeType upgradeType)
    {
        switch (upgradeType)
        {
            case UpgradesManager.UpgradeType.MaxBaseDigZone:
                SetZoneMaxCount(DigZoneEnum.Basic);
                break;
            case UpgradesManager.UpgradeType.MaxDoubleDigZone:
                SetZoneMaxCount(DigZoneEnum.Double);
                break;
            case UpgradesManager.UpgradeType.DMGBaseDigZone:
                SetZoneDamage(DigZoneEnum.Basic);
                break;
            case UpgradesManager.UpgradeType.DMGDoubleDigZone:
                SetZoneDamage(DigZoneEnum.Double);
                break;
            case UpgradesManager.UpgradeType.TimeBaseDigZone:
                SetDigInterval(DigZoneEnum.Basic);
                break;
            case UpgradesManager.UpgradeType.TimeDoubleDigZone:
                SetDigInterval(DigZoneEnum.Double);
                break;
        }
    }

    private void SetZoneMaxCount(DigZoneEnum zoneType)
    {
        DigZoneData zoneData = GetZoneData(zoneType);
        if (zoneData == null)
        {
            return;
        }

        UpgradesManager.UpgradeType upgradeType;
        switch (zoneType)
        {
            case DigZoneEnum.Basic:
                upgradeType = UpgradesManager.UpgradeType.MaxBaseDigZone;
                break;
            case DigZoneEnum.Double:
                upgradeType = UpgradesManager.UpgradeType.MaxDoubleDigZone;
                break;
            default:
                return;
        }

        switch (UpgradesManager.Instance.GetCurrentUpgradeLevel(upgradeType))
        {
            case 0:
                zoneData.maxCount = 1;
                break;
            case 1:
                zoneData.maxCount = 2;
                break;
            case 2:
                zoneData.maxCount = 3;
                break;
            case 3:
                zoneData.maxCount = 4;
                break;
            case 4:
                zoneData.maxCount = 5;
                break;
            case 5:
                zoneData.maxCount = 6;
                break;
            default:
                zoneData.maxCount = 1;
                break;
        }
        zoneData.currentCount++;
    }

    private void SetZoneDamage(DigZoneEnum zoneType)
    {
        DigZoneData zoneData = GetZoneData(zoneType);
        if (zoneData == null)
        {
            return;
        }

        UpgradesManager.UpgradeType upgradeType;
        switch (zoneType)
        {
            case DigZoneEnum.Basic:
                upgradeType = UpgradesManager.UpgradeType.DMGBaseDigZone;
                break;
            case DigZoneEnum.Double:
                upgradeType = UpgradesManager.UpgradeType.DMGDoubleDigZone;
                break;
            default:
                return;
        }

        switch (UpgradesManager.Instance.GetCurrentUpgradeLevel(upgradeType))
        {
            case 0:
                zoneData.damage = 1;
                break;
            case 1:
                zoneData.damage = 2;
                break;
            case 2:
                zoneData.damage = 3;
                break;
            case 3:
                zoneData.damage = 4;
                break;
            case 4:
                zoneData.damage = 5;
                break;
            case 5:
                zoneData.damage = 6;
                break;
            default:
                zoneData.damage = 1;
                break;
        }
    }

    private void SetDigInterval(DigZoneEnum zoneType)
    {
        DigZoneData zoneData = GetZoneData(zoneType);
        if (zoneData == null)
        {
            return;
        }

        UpgradesManager.UpgradeType upgradeType;
        switch (zoneType)
        {
            case DigZoneEnum.Basic:
                upgradeType = UpgradesManager.UpgradeType.TimeBaseDigZone;
                break;
            case DigZoneEnum.Double:
                upgradeType = UpgradesManager.UpgradeType.TimeDoubleDigZone;
                break;
            default:
                return;
        }

        switch (UpgradesManager.Instance.GetCurrentUpgradeLevel(upgradeType))
        {
            case 0:
                zoneData.digInterval = 0.5f;
                break;
            case 1:
                zoneData.digInterval = 0.4f;
                break;
            case 2:
                zoneData.digInterval = 0.3f;
                break;
            case 3:
                zoneData.digInterval = 0.2f;
                break;
            case 4:
                zoneData.digInterval = 0.1f;
                break;
            case 5:
                zoneData.digInterval = 0.05f;
                break;
            default:
                zoneData.digInterval = 0.5f;
                break;
        }
    }
}
