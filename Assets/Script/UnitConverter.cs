using System.Drawing;
using UnityEngine;

public class UnitConverter : MonoBehaviour
{
    public static UnitConverter Instance { get; private set; }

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
    }

    public (int, int) WorldToDirtGrid(Vector2 worldPosition, DirtLayer dirtLayer)
    {
        if (IsPointWithinBounds(worldPosition, dirtLayer.GetComponent<SpriteRenderer>().bounds) == false)
        {
            return (-1, -1);
        }

        (int, int) gridSize = dirtLayer.GetDirtGridSize();
        Vector2 localPosition = dirtLayer.transform.InverseTransformPoint(worldPosition);
        Bounds bounds = dirtLayer.GetComponent<SpriteRenderer>().sprite.bounds;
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
            normalizedX * gridSize.Item1
        );

        int y = Mathf.FloorToInt(
            normalizedY * gridSize.Item2
        );

        return (x, y);
    }

    private bool IsPointWithinBounds(Vector2 point, Bounds bounds)
    {
        return bounds.Contains(point);
    }

    public Vector2 DirtGridToWorld((int, int) gridPosition, DirtLayer dirtLayer)
    {
        SpriteRenderer sr = dirtLayer.GetComponent<SpriteRenderer>();
        (int, int) gridDimensions = dirtLayer.GetDirtGridSize();
        Bounds bounds = sr.sprite.bounds;

        float normalizedX =
            (gridPosition.Item1 + 0.5f) / gridDimensions.Item1;

        float normalizedY =
            (gridPosition.Item2 + 0.5f) / gridDimensions.Item2;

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

        Vector2 localPosition = new Vector2
        (
            localX,
            localY
        );

        return dirtLayer.transform.TransformPoint(localPosition);
    }


}
