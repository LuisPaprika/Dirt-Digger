using UnityEngine;

public class DirtLayerSpawner : MonoBehaviour
{
    [SerializeField] private GameObject dirtLayerPrefab;
    [SerializeField] private Transform dirtLayerSpawnPoint;
    private GameObject currentDirtLayer;
    private GameObject underDirtLayer;
}
