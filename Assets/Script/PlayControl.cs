using UnityEngine;
using UnityEngine.InputSystem;

public class PlayControl : MonoBehaviour
{
    public static PlayControl Instance { get; private set; }
    public InputSystem_Actions inputActions { get; private set; }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        inputActions = new InputSystem_Actions();
        inputActions.Enable();

        inputActions.Player.Attack.performed += OnAttackPerformed;
    }

    private void OnAttackPerformed(InputAction.CallbackContext context)
    {
        if (DragAndDropSystem.Instance.isDragging)
            return;

        Vector2 mouseWorldPosition =
            Camera.main.ScreenToWorldPoint(
            Mouse.current.position.ReadValue()
        );

        Collider2D[] hits =
            Physics2D.OverlapPointAll(mouseWorldPosition);

        foreach (Collider2D hit in hits)
        {
            if (hit.TryGetComponent(out DirtLayer dirtLayer))
            {
                if (dirtLayer != DirtLayerSpawner.Instance.GetCurrentDirtLayer())
                {
                    continue;
                }
                    

                (int, int) clickedGrid = UnitConverter.Instance.WorldToDirtGrid(mouseWorldPosition, dirtLayer);
                dirtLayer.DamageDirt(clickedGrid);
            }
        }
    }
}
