using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class DirtLayer : MonoBehaviour
{
    [SerializeField] private GameObject hiddenItemPrefab;
    public InputSystem_Actions inputActions { get; private set; }
    public static DirtLayer Instance { get; private set; }
    private HiddenItemData[] hiddenItems;
    private bool isOnTopLayer = false;
    private int[,] dirtGrid = new int[15, 10];
    private int[,] crackGrid = new int[15, 10];
    private SpriteRenderer spriteRenderer;
    private Texture2D maskTexture;


    [SerializeField] private Sprite crackStage1;
    [SerializeField] private Sprite crackStage2;
    [SerializeField] private Sprite crackStage3;
    private Texture2D crackTexture;
    private Texture2D[] resizedCrackStages;

    void Awake()
    {
        Instance = this;

        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        PlayControl.Instance.inputActions.Player.Attack.performed += ctx => HandleClick();
    }

    public void Setup((int, int) gridSize, List<HiddenItemData> hiddenItems)
    {
        InitDirtGrid(gridSize);
        CreateMask();
        CreateCrackTexture();
        CreateCrackStages();

        this.hiddenItems = hiddenItems.ToArray();
        SpawnHiddenItem();
    }


    private void InitDirtGrid((int, int) gridSize)
    {
        dirtGrid = new int[gridSize.Item1, gridSize.Item2];
        crackGrid = new int[gridSize.Item1, gridSize.Item2];

        for (int i = 0; i < dirtGrid.GetLength(0); i++)
        {
            for (int j = 0; j < dirtGrid.GetLength(1); j++)
            {
                dirtGrid[i, j] = 4;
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

    private Vector2Int GetCellPixelSize()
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

    private void SpawnHiddenItem()
    {
        int gridWidth = dirtGrid.GetLength(0);
        int gridHeight = dirtGrid.GetLength(1);
        int margin = 4; // Margin from grid edges

        // Calculate valid spawn area with margins
        int minX = margin;
        int maxX = gridWidth - margin - 1;
        int minY = margin;
        int maxY = gridHeight - margin - 1;

        // Spawn all items in hiddenItems array
        foreach (HiddenItemData itemData in hiddenItems)
        {
            // Generate random grid position within margins
            (int, int) spawnGrid = (
                Random.Range(minX, maxX + 1),
                Random.Range(minY, maxY + 1)
            );

            Vector2 worldPosition = UnitConverter.Instance.DirtGridToWorld(spawnGrid, (gridWidth, gridHeight), this);

            GameObject obj = Instantiate(
                hiddenItemPrefab,
                worldPosition,
                Quaternion.identity,
                this.transform
            );

            HiddenItemObject item = obj.GetComponent<HiddenItemObject>();
            item.Setup(itemData, this);
            item.SetSortingOrder(this);
        }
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

    private void HandleClick()
    {
        if (!isOnTopLayer)
        {
            return;
        }

        Vector2 mouseWorldPosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        Collider2D hit = Physics2D.OverlapPoint(mouseWorldPosition);

        if (hit == null || hit.gameObject != gameObject)
        {
            return;
        }

        (int, int) clickedGrid = UnitConverter.Instance.WorldToDirtGrid(mouseWorldPosition, (dirtGrid.GetLength(0), dirtGrid.GetLength(1)), this);
        int gridX = clickedGrid.Item1;
        int gridY = clickedGrid.Item2;
        DamageDirt((gridX, gridY));
    }

    private void DamageDirt((int, int) grid)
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
            if (IsDiggedEnough())
            {
                Debug.Log("Dirt layer cleared!");
                DirtLayerSpawner.Instance.OnDirtLayerCleared();
            }
            return;
        }

        crackGrid[grid.Item1, grid.Item2]++;

        int stage = crackGrid[grid.Item1, grid.Item2];

        if (stage <= 3)
        {
            ShowCrack(grid, stage - 1);
        }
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

    public bool IsDiggedEnough()
    {
        int totalCells = dirtGrid.GetLength(0) * dirtGrid.GetLength(1);
        int dugCells = 0;

        for (int i = 0; i < dirtGrid.GetLength(0); i++)
        {
            for (int j = 0; j < dirtGrid.GetLength(1); j++)
            {
                if (dirtGrid[i, j] == 0)
                {
                    dugCells++;
                }
            }
        }

        float dugPercentage = (float)dugCells / totalCells;
        return dugPercentage >= 0.9f;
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

    public void ClickAllDirt()
    {
        for (int i = 0; i < dirtGrid.GetLength(0); i++)
        {
            for (int j = 0; j < dirtGrid.GetLength(1); j++)
            {
                DamageDirt((i, j));
            }
        }

    }

}
