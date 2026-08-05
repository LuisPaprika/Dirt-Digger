using UnityEngine;
using UnityEngine.InputSystem;

public class DirtLayer : MonoBehaviour
{
    public InputSystem_Actions inputActions { get; private set; }
    private bool[,] dirtGrid = new bool[120, 80];
    private SpriteRenderer spriteRenderer;
    private Texture2D maskTexture;

    void Awake()
    {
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
    }

    private void CreateMask()
    {
        Texture2D spriteTexture = spriteRenderer.sprite.texture;
        maskTexture = new Texture2D(spriteTexture.width, spriteTexture.height, TextureFormat.RGBA32, false);

        Color[] colors = new Color[spriteTexture.width * spriteTexture.height];

        for (int i = 0; i < colors.Length; i++)
        {
            colors[i] = Color.white;
        }

        maskTexture.SetPixels(colors);
        maskTexture.Apply();
    }

    private Vector2Int WorldToGrid(Vector2 wordlPosition)
    {
        Vector2 localPosition = transform.InverseTransformPoint(wordlPosition);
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

        Debug.Log("Clicked grid: " + WorldToGrid(mouseWorldPosition));
    }
}
