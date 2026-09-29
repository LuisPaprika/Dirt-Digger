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
                int DMGClickLevel = UpgradesManager.Instance.GetCurrentUpgradeLevel(UpgradesManager.UpgradeType.DMGClick);
                int damageAmount = 1; // Default damage amount
                switch (DMGClickLevel)
                {
                    case 0:
                        damageAmount = 1;
                        break;
                    case 1:
                        damageAmount = 2;
                        break;
                    case 2:
                        damageAmount = 3;
                        break;
                    case 3:
                        damageAmount = 4;
                        break;
                    case 4:
                        damageAmount = 5;
                        break;
                    case 5:
                        damageAmount = 6;
                        break;
                    default:
                        damageAmount = 1;
                        break;
                }
                Debug.Log($"Click Damage Amount: {damageAmount}");
                dirtLayer.DamageDirt(clickedGrid, damageAmount);
            }
        }
    }
}
