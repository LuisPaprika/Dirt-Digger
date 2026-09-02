using UnityEngine;
using UnityEngine.InputSystem;

public class DiggingZoneManager : MonoBehaviour
{
    public static DiggingZoneManager Instance { get; private set; }
    [SerializeField] private GameObject diggingZoneBlockPrefab;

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

    public void SpawnDiggingZone()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(mousePos);

        GameObject diggingZone = Instantiate(diggingZoneBlockPrefab, mouseWorldPos, Quaternion.identity);
        diggingZone.GetComponent<IDragAndDrop>().Drag();
    }
}
