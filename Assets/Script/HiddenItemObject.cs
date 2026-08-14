using UnityEngine;

public class HiddenItemObject : MonoBehaviour
{
    private DirtLayer parentDirtLayer;
    private const float MinHiddenItemSize = 2.25f;
    private const float MaxHiddenItemSize = 3f;

    public HiddenItemData data;
    private bool isUncovered = false;
    private SpriteRenderer spriteRenderer;

    void Update()
    {
        CheckUncovered();
    }

    public void Setup(HiddenItemData itemData, DirtLayer dirtLayer)
    {
        data = itemData;
        parentDirtLayer = dirtLayer;

        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = data.sprite;

        Bounds spriteBounds = spriteRenderer.sprite.bounds;
        float maxDimension = Mathf.Max(spriteBounds.size.x, spriteBounds.size.y);

        float scale = 1f;

        if (maxDimension < MinHiddenItemSize)
        {
            scale = MinHiddenItemSize / maxDimension;
        }
        else if (maxDimension > MaxHiddenItemSize)
        {
            scale = MaxHiddenItemSize / maxDimension;
        }

        transform.localScale = new Vector3(scale, scale, 1f);
    }

    public void SetSortingOrder(DirtLayer dirtLayer)
    {
        spriteRenderer.sortingOrder = dirtLayer.GetSortingOrder() - 1;
    }

    // private void OnDrawGizmos()
    // {
    //     if (data == null)
    //         return;

    //     Vector2[] samplePoints =
    //     {
    //     new Vector2(0.01f, 0.01f), // Bottom-left
    //     new Vector2(0.99f, 0.01f), // Bottom-right
    //     new Vector2(0.01f, 0.99f), // Top-left
    //     new Vector2(0.99f, 0.99f), // Top-right
    //     new Vector2(0.5f, 0.5f)     // Center
    // };

    //     Gizmos.color = Color.yellow;

    //     for (int y = 0; y < data.height; y++)
    //     {
    //         for (int x = 0; x < data.width; x++)
    //         {
    //             // Don't draw points for empty cells
    //             if (!data.GetCell(x, y))
    //                 continue;

    //             (int, int) itemGrid =
    //                 (x, y);

    //             foreach (Vector2 sample in samplePoints)
    //             {
    //                 Vector2 worldPosition =
    //                     ItemGridToWorld(itemGrid, sample);

    //                 Gizmos.DrawSphere(
    //                     worldPosition,
    //                     0.05f
    //                 );
    //             }
    //         }
    //     }
    // }

    private bool IsThisCellCovered((int, int) itemGrid)
    {
        Vector2[] samplePoints =
        {
            new Vector2(0f, 0f),   // bottom-left
            new Vector2(1f, 0f),   // bottom-right
            new Vector2(0f, 1f),   // top-left
            new Vector2(1f, 1f),   // top-right
            new Vector2(0.5f, 0.5f) // center
        };

        int uncoveredSampleCount = 0;

        foreach (Vector2 sample in samplePoints)
        {
            Vector2 worldPosition =
                ItemGridToWorld(itemGrid, sample);

            (int, int) dirtGrid = UnitConverter.Instance.WorldToDirtGrid(worldPosition, parentDirtLayer.GetDirtGridSize(), parentDirtLayer);
            if (!parentDirtLayer.IsDirt(dirtGrid))
            {
                uncoveredSampleCount++;
            }
        }

        return uncoveredSampleCount < 3;
    }

    private bool CheckUncovered()
    {
        if (isUncovered)
            return true;

        int activeCellCount = 0;
        int uncoveredCellCount = 0;

        for (int itemY = 0; itemY < data.height; itemY++)
        {
            for (int itemX = 0; itemX < data.width; itemX++)
            {
                if (!data.GetCell(itemX, itemY))
                    continue;

                activeCellCount++;

                if (!IsThisCellCovered((itemX, itemY)))
                {
                    uncoveredCellCount++;
                }
            }
        }

        if (activeCellCount == 0)
            return false;

        float uncoveredRatio = (float)uncoveredCellCount / activeCellCount;

        if (uncoveredRatio < 0.9f)
            return false;

        isUncovered = true;

        OnUncovered();

        return true;
    }

    private Vector2 ItemGridToWorld(
    (int, int) itemGrid,
    Vector2 positionInCell)
    {
        Bounds bounds = spriteRenderer.sprite.bounds;

        float cellWidth =
            bounds.size.x / data.width;

        float cellHeight =
            bounds.size.y / data.height;


        float localX =
            bounds.min.x +
            (itemGrid.Item1 + positionInCell.x) * cellWidth;

        float localY =
            bounds.min.y +
            (itemGrid.Item2 + positionInCell.y) * cellHeight;


        return transform.TransformPoint(
            new Vector3(localX, localY, 0f)
        );
    }

    private void OnUncovered()
    {
        Debug.Log(
            data.name + " is completely uncovered!"
        );
        WalletManager.Instance.AddToWallet(data.value);
        Destroy(gameObject);
    }
}
