using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ZoneButton : MonoBehaviour
{
    [SerializeField] private DiggingZoneManager.DigZoneEnum zoneTypeToSpawn;
    [SerializeField] private TMP_Text zoneCountText;
    [SerializeField] private TMP_Text buttonTitleText;
    private DiggingZoneManager.DigZoneData diggingZoneData;

    void Start()
    {
        diggingZoneData = DiggingZoneManager.Instance.GetZoneData(zoneTypeToSpawn);
        UpdateButtonText();
    }

    void Update()
    {
        UpdateButtonText();
        if(!DiggingZoneManager.Instance.CanSpawnZone(zoneTypeToSpawn))
        {
            gameObject.GetComponent<Button>().interactable = false;
        }
        else
        {
            gameObject.GetComponent<Button>().interactable = true;
        }
    }
    public void GetDiggingZone()
    {
        if(diggingZoneData == null)
        {
            return;
        }
        DiggingZoneManager.Instance.SpawnDiggingZone(diggingZoneData.type);
    }

    private void UpdateButtonText()
    {
        if (zoneCountText != null)
        {
            
            var (current, max) = diggingZoneData != null ? (diggingZoneData.currentCount, diggingZoneData.maxCount) : (-1, -1);
            if (current == -1 || max == -1)
            {
                zoneCountText.text = "N/A";
                return;
            }
            zoneCountText.text = $"{current}/{max}";

            buttonTitleText.text = diggingZoneData.type.ToString();
        }
    }
}
