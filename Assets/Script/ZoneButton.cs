using UnityEngine;

public class ZoneButton : MonoBehaviour
{
    public void GetDiggingZone()
    {
        DiggingZoneManager.Instance.SpawnDiggingZone();
    }
}
