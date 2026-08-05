using UnityEngine;

public class HiddenItemSpawner : MonoBehaviour
{
    [SerializeField] private GameObject hiddenItemPrefab;

    [SerializeField] private HiddenItemData itemData;

    [SerializeField] private Vector2Int gridPosition;

    void Start()
    {
        Spawn();
    }

    public void Spawn()
    {
        Vector3 position = GridToWorld(gridPosition);


        GameObject obj = Instantiate(
            hiddenItemPrefab,
            position,
            Quaternion.identity
        );


        HiddenItemObject item =
            obj.GetComponent<HiddenItemObject>();


        item.Setup(itemData);
    }


    private Vector3 GridToWorld(Vector2Int grid)
    {
        float cellSize = 1f;


        return new Vector3(
            grid.x * cellSize,
            grid.y * cellSize,
            0
        );
    }
}