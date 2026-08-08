using UnityEngine;

public class HiddenItemObject : MonoBehaviour
{
    public HiddenItemData data;
    private bool isUncovered = false;

    void Update()
    {
        CheckUncovered();
    }

    public void Setup(HiddenItemData itemData)
    {
        data = itemData;

        GetComponent<SpriteRenderer>().sprite = data.sprite;
    }

    private void OnDrawGizmos()
    {
        if (data == null)
            return;

        Vector2[] samplePoints =
        {
        new Vector2(0.01f, 0.01f), // Bottom-left
        new Vector2(0.99f, 0.01f), // Bottom-right
        new Vector2(0.01f, 0.99f), // Top-left
        new Vector2(0.99f, 0.99f), // Top-right
        new Vector2(0.5f, 0.5f)     // Center
    };

        Gizmos.color = Color.white;

        for (int y = 0; y < data.height; y++)
        {
            for (int x = 0; x < data.width; x++)
            {
                // Don't draw points for empty cells
                if (!data.GetCell(x, y))
                    continue;

                Vector2Int itemGrid =
                    new Vector2Int(x, y);

                foreach (Vector2 sample in samplePoints)
                {
                    Vector3 worldPosition =
                        ItemGridToWorld(itemGrid, sample);

                    Gizmos.DrawSphere(
                        worldPosition,
                        0.02f
                    );
                }
            }
        }
    }

    private bool IsThisCellCovered(Vector2Int itemGrid)
    {
        Vector2[] samplePoints =
        {
        new Vector2(0f, 0f),   // bottom-left
        new Vector2(1f, 0f),   // bottom-right
        new Vector2(0f, 1f),   // top-left
        new Vector2(1f, 1f),   // top-right
        new Vector2(0.5f, 0.5f) // center
    };

        foreach (Vector2 sample in samplePoints)
        {
            Vector3 worldPosition =
                ItemGridToWorld(itemGrid, sample);

            Debug.Log("Item grid: " + itemGrid + " Checking world position: " + worldPosition);
            Vector2Int dirtGrid = DirtLayer.Instance.WorldToDirtGrid(worldPosition);
            if (DirtLayer.Instance.IsDirt(dirtGrid))
            {
                Debug.Log("Item cell: " + itemGrid.x + ", " + itemGrid.y + " is covered by dirt at: " + dirtGrid.x + ", " + dirtGrid.y);
                return true;
            }
        }

        return false;
    }

    public bool CheckUncovered()
    {
        if (isUncovered)
            return true;

        for (int itemY = 0; itemY < data.height; itemY++)
        {
            for (int itemX = 0; itemX < data.width; itemX++)
            {
                if (!data.GetCell(itemX, itemY))
                    continue;

                if (IsThisCellCovered(new Vector2Int(itemX, itemY)))
                {
                    return false;
                }
            }
        }

        isUncovered = true;

        OnUncovered();

        return true;
    }

    private Vector3 ItemGridToWorld(
    Vector2Int itemGrid,
    Vector2 positionInCell)
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();

        Bounds bounds = sr.sprite.bounds;

        float cellWidth =
            bounds.size.x / data.width;

        float cellHeight =
            bounds.size.y / data.height;


        float localX =
            bounds.min.x +
            (itemGrid.x + positionInCell.x) * cellWidth;

        float localY =
            bounds.min.y +
            (itemGrid.y + positionInCell.y) * cellHeight;


        return transform.TransformPoint(
            new Vector3(localX, localY, 0f)
        );
    }

    private void OnUncovered()
    {
        Debug.Log(
            data.name + " is completely uncovered!"
        );
    }
}
