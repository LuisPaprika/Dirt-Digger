using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class DirtLayer : MonoBehaviour
{
    [SerializeField] private GameObject hiddenItemPrefab;
    [SerializeField] private HiddenItemData itemData;
    public InputSystem_Actions inputActions { get; private set; }
    public static DirtLayer Instance { get; private set; }
    private int[,] dirtGrid = new int[20, 15];
    private int[,] crackGrid = new int[20, 15];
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
                dirtGrid[i, j] = 4;
            }
        }

        CreateMask();
        CreateCrackTexture();
        CreateCrackStages();
        SpawnHiddenItem(itemData, (Random.Range(5, 10), 5));
    }

    private void Setup((int, int) gridSize, List<HiddenItemData> possibleItems)
    {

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

    private void SpawnHiddenItem(HiddenItemData itemData, (int, int) dirtGridPosition)
    {
        Vector2 worldPosition = UnitConverter.Instance.DirtGridToWorld(dirtGridPosition, (dirtGrid.GetLength(0), dirtGrid.GetLength(1)), this);

        GameObject obj = Instantiate(
            hiddenItemPrefab,
            worldPosition,
            Quaternion.identity
        );

        HiddenItemObject item = obj.GetComponent<HiddenItemObject>();

        item.Setup(itemData, this);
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
}
