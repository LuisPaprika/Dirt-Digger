using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class DirtLayer : MonoBehaviour
{
    [SerializeField] private GameObject hiddenItemPrefab;
    public InputSystem_Actions inputActions { get; private set; }
    private bool isOnTopLayer = false;
    private int[,] dirtGrid;
    private int[,] crackGrid;
    private int[,] zoneGrid;
    private int[,] zoneOverlayGrid;
    private DirtLayerSO dirtLayerData;
    private SpriteRenderer spriteRenderer;
    private Texture2D maskTexture;


    [SerializeField] private Sprite crackStage1;
    [SerializeField] private Sprite crackStage2;
    [SerializeField] private Sprite crackStage3;
    private Texture2D crackTexture;
    private Texture2D[] resizedCrackStages;

    private float depthPercentage; //How deep is this layer related to whole layer count

    private Texture2D zoneOverlayTexture;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        UpdateZoneOverlayTexture();
    }

    public void Setup(DirtLayerSO dirtLayerData, float depthPercentage)
    {
        this.dirtLayerData = dirtLayerData;
        InitDirtGrid();
        CreateMask();
        CreateCrackTexture();
        CreateCrackStages();
        CreateZoneOverlayTexture();

        this.depthPercentage = depthPercentage;
        StartSpawnHiddenItems();
    }

    public bool IsZoneOverlayGridOccupied((int, int) grid)
    {
        if (grid.Item1 < 0 || grid.Item1 >= zoneOverlayGrid.GetLength(0) ||
            grid.Item2 < 0 || grid.Item2 >= zoneOverlayGrid.GetLength(1))
        {
            return false;
        }

        return zoneOverlayGrid[grid.Item1, grid.Item2] > 0;
    }

    public bool IsGridOutOfBounds((int, int) grid)
    {
        return grid.Item1 < 0 || grid.Item1 >= dirtGrid.GetLength(0) ||
               grid.Item2 < 0 || grid.Item2 >= dirtGrid.GetLength(1);
    }

    private void CreateZoneOverlayTexture()
    {
        zoneOverlayTexture = new Texture2D(dirtGrid.GetLength(0), dirtGrid.GetLength(1), TextureFormat.RGBA32, false);

        Color[] colors = new Color[dirtGrid.GetLength(0) * dirtGrid.GetLength(1)];

        for (int i = 0; i < colors.Length; i++)
        {
            colors[i] = Color.clear; // Set the color to yellow for the zone overlay
        }

        zoneOverlayTexture.filterMode = FilterMode.Point;
        zoneOverlayTexture.wrapMode = TextureWrapMode.Clamp;
        zoneOverlayTexture.SetPixels(colors);
        zoneOverlayTexture.Apply();

        spriteRenderer.material.SetTexture("_ZoneTex", zoneOverlayTexture);
    }

    public void SetZoneOverlayGrid((int, int) grid, int value)
    {
        if (grid.Item1 < 0 || grid.Item1 >= zoneOverlayTexture.width ||
            grid.Item2 < 0 || grid.Item2 >= zoneOverlayTexture.height)
        {
            return;
        }

        zoneOverlayGrid[grid.Item1, grid.Item2] = value;
    }

    private void UpdateZoneOverlayTexture()
    {
        for (int i = 0; i < zoneOverlayGrid.GetLength(0); i++)
        {
            for (int j = 0; j < zoneOverlayGrid.GetLength(1); j++)
            {
                if (zoneOverlayGrid[i, j] == 1)
                {
                    zoneOverlayTexture.SetPixel(i, j, Color.green);
                }
                else if (zoneOverlayGrid[i, j] == 0)
                {
                    zoneOverlayTexture.SetPixel(i, j, Color.clear);
                }
            }
        }
        zoneOverlayTexture.Apply();
    }


    private void InitDirtGrid()
    {
        dirtGrid = new int[dirtLayerData.gridWidth, dirtLayerData.gridHeight];
        crackGrid = new int[dirtLayerData.gridWidth, dirtLayerData.gridHeight];
        zoneGrid = new int[dirtLayerData.gridWidth, dirtLayerData.gridHeight];
        zoneOverlayGrid = new int[dirtLayerData.gridWidth, dirtLayerData.gridHeight];

        for (int i = 0; i < dirtGrid.GetLength(0); i++)
        {
            for (int j = 0; j < dirtGrid.GetLength(1); j++)
            {
                dirtGrid[i, j] = dirtLayerData.gridHealth;
                crackGrid[i, j] = 0;
            }
        }
    }

    private Texture2D ResizeTexture(
    Texture2D source,
    int width,
    int height)
    {
        Texture2D result = new Texture2D(
            width,
            height,
            TextureFormat.RGBA32,
            false
        );

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                float u = (x + 0.5f) / width;
                float v = (y + 0.5f) / height;

                Color pixel =
                    source.GetPixelBilinear(u, v);

                result.SetPixel(x, y, pixel);
            }
        }

        result.Apply();

        return result;
    }

    private void CreateCrackStages()
    {
        Vector2Int cellSize =
            GetCellPixelSize();

        resizedCrackStages = new Texture2D[3];

        resizedCrackStages[0] =
            ResizeTexture(
                crackStage1.texture,
                cellSize.x,
                cellSize.y
            );

        resizedCrackStages[1] =
            ResizeTexture(
                crackStage2.texture,
                cellSize.x,
                cellSize.y
            );

        resizedCrackStages[2] =
            ResizeTexture(
                crackStage3.texture,
                cellSize.x,
                cellSize.y
            );
    }


    public (float, float) GetSingleDirtGridWorldSize()
    {
        Vector2Int cellSize = GetCellPixelSize();

        float worldWidth = cellSize.x / 100f;
        float worldHeight = cellSize.y / 100f;

        return (worldWidth, worldHeight);
    }

    public Vector2Int GetCellPixelSize()
    {
        int cellWidth =
            crackTexture.width /
            dirtGrid.GetLength(0);

        int cellHeight =
            crackTexture.height /
            dirtGrid.GetLength(1);

        return new Vector2Int(
            cellWidth,
            cellHeight
        );
    }

    private void CreateCrackTexture()
    {
        int textureWidth = spriteRenderer.sprite.texture.width;
        int textureHeight = spriteRenderer.sprite.texture.height;

        crackTexture = new Texture2D(
            textureWidth,
            textureHeight,
            TextureFormat.RGBA32,
            false
        );

        // Start completely invisible
        Color[] pixels =
            new Color[textureWidth * textureHeight];

        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = Color.clear;
        }

        crackTexture.SetPixels(pixels);
        crackTexture.Apply();

        spriteRenderer.material.SetTexture(
            "_CrackTex",
            crackTexture
        );
    }

    private void StartSpawnHiddenItems()
    {
        for (int i = 0; i < dirtLayerData.guaranteedItemCount; i++)
        {
            if (dirtLayerData.possibleItems == null ||
                dirtLayerData.possibleItems.Length == 0)
                continue;

            HiddenItemData item =
                dirtLayerData.possibleItems[
                    Random.Range(
                        0,
                        dirtLayerData.possibleItems.Length
                    )
                ];

            SpawnHiddenItem(item);
        }

        for (int i = 0; i < dirtLayerData.maxItemCount - dirtLayerData.guaranteedItemCount; i++)
        {
            float roll = Random.Range(0f, 100f);

            if (roll > dirtLayerData.itemSpawnPercentage)
                continue;

            if (dirtLayerData.possibleItems == null ||
                dirtLayerData.possibleItems.Length == 0)
                continue;

            HiddenItemData item =
                dirtLayerData.possibleItems[
                    Random.Range(
                        0,
                        dirtLayerData.possibleItems.Length
                    )
                ];

            SpawnHiddenItem(item);
        }
    }

    private void SpawnHiddenItem(HiddenItemData itemData)
    {
        int gridWidth = dirtGrid.GetLength(0);
        int gridHeight = dirtGrid.GetLength(1);
        int margin = 3; // Margin from grid edges

        // Calculate valid spawn area with margins
        int minX = margin;
        int maxX = gridWidth - margin - 1;
        int minY = margin;
        int maxY = gridHeight - margin - 1;

        // Generate random grid position within margins
        (int, int) spawnGrid = (
            Random.Range(minX, maxX + 1),
            Random.Range(minY, maxY + 1)
        );

        Vector2 worldPosition = UnitConverter.Instance.DirtGridToWorld(spawnGrid, this);

        Quaternion spawnRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));

        GameObject obj = Instantiate(
            hiddenItemPrefab,
            worldPosition,
            spawnRotation,
            this.transform
        );

        HiddenItemObject item = obj.GetComponent<HiddenItemObject>();
        item.Setup(itemData, this);
        item.SetSortingOrder(this);

    }

    private int GetCrackStageFromHealth((int, int) grid)
    {
        if (dirtLayerData == null || dirtGrid[grid.Item1, grid.Item2] <= 0 || dirtLayerData.gridHealth <= 0)
        {
            return 0;
        }

        float healthRatio = (float)dirtGrid[grid.Item1, grid.Item2] / dirtLayerData.gridHealth;

        if (healthRatio > 0.67f)
        {
            return 0;
        }

        if (healthRatio > 0.34f)
        {
            return 1;
        }

        return 2;
    }

    public bool IsDirt((int, int) grid)
    {
        if (grid.Item1 < 0 || grid.Item1 >= dirtGrid.GetLength(0) ||
            grid.Item2 < 0 || grid.Item2 >= dirtGrid.GetLength(1))
        {
            return false;
        }

        return dirtGrid[grid.Item1, grid.Item2] > 0;
    }

    private void ShowCrack((int, int) grid, int stage)
    {
        // Get the size of ONE dirt grid cell in pixels
        Vector2Int cellSize = GetCellPixelSize();

        // Find where this grid cell starts inside crackTexture
        int startX = grid.Item1 * cellSize.x;
        int startY = grid.Item2 * cellSize.y;

        // Get the already-resized crack image
        Texture2D crack = resizedCrackStages[stage];

        // Copy the crack image pixel-by-pixel
        for (int x = 0; x < cellSize.x; x++)
        {
            for (int y = 0; y < cellSize.y; y++)
            {
                Color pixel = crack.GetPixel(x, y);

                crackTexture.SetPixel(
                    startX + x,
                    startY + y,
                    pixel
                );
            }
        }

        crackTexture.Apply();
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

    // public void OnGridClicked()
    // {
    //     if (!isOnTopLayer)
    //     {
    //         return;
    //     }

    //     Vector2 mouseWorldPosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

    //     (int, int) clickedGrid = UnitConverter.Instance.WorldToDirtGrid(mouseWorldPosition, this);
    //     int gridX = clickedGrid.Item1;
    //     int gridY = clickedGrid.Item2;
    //     DamageDirt((gridX, gridY));
    // }

    public void SetZoneGrid((int, int) grid, int value)
    {
        if (grid.Item1 < 0 || grid.Item1 >= zoneGrid.GetLength(0) ||
            grid.Item2 < 0 || grid.Item2 >= zoneGrid.GetLength(1))
        {
            return;
        }

        zoneGrid[grid.Item1, grid.Item2] = value;
    }


    public void DamageDirt((int, int) grid)
    {
        if (dirtGrid[grid.Item1, grid.Item2] == 0)
            return;

        dirtGrid[grid.Item1, grid.Item2]--;
        if (dirtGrid[grid.Item1, grid.Item2] <= 0)
        {
            dirtGrid[grid.Item1, grid.Item2] = 0;
            maskTexture.SetPixel(grid.Item1, grid.Item2, Color.clear);
            maskTexture.Apply();

            ClearCrack(grid);
            WalletManager.Instance.AddToWallet(dirtLayerData.valueForEachGrid);
            if (IsDiggedEnough())
            {
                DirtLayerSpawner.Instance.OnDirtLayerCleared();
            }
            return;
        }

        crackGrid[grid.Item1, grid.Item2] = GetCrackStageFromHealth(grid);
        ShowCrack(grid, crackGrid[grid.Item1, grid.Item2]);
    }

    private void ClearCrack((int, int) grid)
    {
        Vector2Int cellSize = GetCellPixelSize();

        int startX = grid.Item1 * cellSize.x;
        int startY = grid.Item2 * cellSize.y;

        for (int x = 0; x < cellSize.x; x++)
        {
            for (int y = 0; y < cellSize.y; y++)
            {
                crackTexture.SetPixel(
                    startX + x,
                    startY + y,
                    Color.clear
                );
            }
        }

        crackTexture.Apply();
    }

    public (int, int) GetDirtGridSize()
    {
        return (dirtGrid.GetLength(0), dirtGrid.GetLength(1));
    }

    public void SetIsOnTopLayer(bool value)
    {
        isOnTopLayer = value;
    }

    private bool IsDiggedEnough()
    {
        for (int i = 0; i < dirtGrid.GetLength(0); i++)
        {
            for (int j = 0; j < dirtGrid.GetLength(1); j++)
            {
                if (dirtGrid[i, j] > 0)
                {
                    return false;
                }
            }
        }

        return true;
    }

    public void SetSpriteColor(Color color)
    {
        spriteRenderer.color = color;
    }

    public int GetSortingOrder()
    {
        return spriteRenderer.sortingOrder;
    }

    public void SetSortingOrder(int order)
    {
        spriteRenderer.sortingOrder = order;
    }

    public bool IsTopLayer()
    {
        return isOnTopLayer;
    }

    public (int, int) GetRandomDirtGrid()
    {
        for (int i = 0; i < dirtGrid.GetLength(0); i++)
        {
            for (int j = 0; j < dirtGrid.GetLength(1); j++)
            {
                if (dirtGrid[i, j] > 0)
                {
                    return (i, j);
                }
            }
        }

        return (-1, -1);
    }

    public void ClickAllDirt()
    {
        for (int i = 0; i < dirtGrid.GetLength(0); i++)
        {
            for (int j = 0; j < dirtGrid.GetLength(1); j++)
            {
                if (IsDiggedEnough())
                {
                    return;
                }

                if (dirtGrid[i, j] > 0)
                {
                    DamageDirt((i, j));
                }

            }
        }

    }

    public bool IsGridOccupiedByZone((int, int) grid)
    {
        if (grid.Item1 < 0 || grid.Item1 >= zoneGrid.GetLength(0) ||
            grid.Item2 < 0 || grid.Item2 >= zoneGrid.GetLength(1))
        {
            return false;
        }

        return zoneGrid[grid.Item1, grid.Item2] > 0;
    }



}
