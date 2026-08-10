using UnityEngine;
using UnityEngine.InputSystem;

public class DirtLayer : MonoBehaviour
{
    [SerializeField] private GameObject hiddenItemPrefab;
    [SerializeField] private HiddenItemData itemData;
    public InputSystem_Actions inputActions { get; private set; }
    public static DirtLayer Instance { get; private set; }
    private bool[,] dirtGrid = new bool[15, 10];
    private SpriteRenderer spriteRenderer;
    private Texture2D maskTexture;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }

        inputActions = new InputSystem_Actions();
        inputActions.Enable();

        inputActions.Player.Attack.performed += ctx => HandleClick();

        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        for (int i = 0; i < dirtGrid.GetLength(0); i++)
        {
            for (int j = 0; j < dirtGrid.GetLength(1); j++)
            {
                dirtGrid[i, j] = true;
            }
        }

        CreateMask();
        SpawnHiddenItem(itemData, new Vector2Int(Random.Range(5, 10), 5));
    }

    private void SpawnHiddenItem(HiddenItemData itemData, Vector2Int dirtGridPosition)
    {

        Vector2 worldPosition = DirtGridToWorld(dirtGridPosition);

        GameObject obj = Instantiate(
            hiddenItemPrefab,
            worldPosition,
            Quaternion.identity
        );

        HiddenItemObject item = obj.GetComponent<HiddenItemObject>();

        item.Setup(itemData);
    }

    public Vector3 DirtGridToWorld(Vector2Int grid)
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();

        Bounds bounds = sr.sprite.bounds;

        float normalizedX =
            (grid.x + 0.5f) / dirtGrid.GetLength(0);

        float normalizedY =
            (grid.y + 0.5f) / dirtGrid.GetLength(1);

        float localX = Mathf.Lerp(
            bounds.min.x,
            bounds.max.x,
            normalizedX
        );

        float localY = Mathf.Lerp(
            bounds.min.y,
            bounds.max.y,
            normalizedY
        );

        Vector3 localPosition = new Vector3(
            localX,
            localY,
            0f
        );

        return transform.TransformPoint(localPosition);
    }

    public bool IsDirt(Vector2Int grid)
    {
        if (grid.x < 0 || grid.x >= dirtGrid.GetLength(0) ||
            grid.y < 0 || grid.y >= dirtGrid.GetLength(1))
        {
            return false;
        }

        return dirtGrid[grid.x, grid.y];
    }

    private void CreateMask()
    {
        maskTexture = new Texture2D(dirtGrid.GetLength(0), dirtGrid.GetLength(1), TextureFormat.RGBA32, false);

        Color[] colors = new Color[dirtGrid.GetLength(0) * dirtGrid.GetLength(1)];

        for (int i = 0; i < colors.Length; i++)
        {
            colors[i] = Color.white;
        }

        maskTexture.filterMode = FilterMode.Point;
        maskTexture.wrapMode = TextureWrapMode.Clamp;
        maskTexture.SetPixels(colors);
        maskTexture.Apply();

        spriteRenderer.material.SetTexture("_MaskTex", maskTexture);
    }

    public Vector2Int WorldToDirtGrid(Vector2 worldPosition)
    {
        Vector2 localPosition = transform.InverseTransformPoint(worldPosition);
        Bounds bounds = gameObject.GetComponent<SpriteRenderer>().sprite.bounds;
        float normalizedX =
            Mathf.InverseLerp(
                bounds.min.x,
                bounds.max.x,
                localPosition.x
            );

        float normalizedY =
            Mathf.InverseLerp(
                bounds.min.y,
                bounds.max.y,
                localPosition.y
            );


        int x = Mathf.FloorToInt(
            normalizedX * dirtGrid.GetLength(0)
        );

        int y = Mathf.FloorToInt(
            normalizedY * dirtGrid.GetLength(1)
        );

        return new Vector2Int(x, y);
    }


    private void HandleClick()
    {
        Vector2 mouseWorldPosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        Collider2D hit = Physics2D.OverlapPoint(mouseWorldPosition);

        if (hit == null || hit.gameObject != gameObject)
        {
            return;
        }

        Vector2Int clickedGrid = WorldToDirtGrid(mouseWorldPosition);
        int gridX = clickedGrid.x;
        int gridY = clickedGrid.y;

        maskTexture.SetPixel(gridX, gridY, Color.clear);
        dirtGrid[gridX, gridY] = false;

        maskTexture.Apply();
    }
}
