using UnityEngine;
using UnityEngine.InputSystem;

public class DragAndDropSystem : MonoBehaviour
{
    public static DragAndDropSystem Instance { get; private set; }
    public bool isDragging { get; private set; }
    private InputSystem_Actions inputAction;
    private IDragAndDrop selectedDraggable;
    private bool allowDragAndDrop = true;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        inputAction = PlayControl.Instance.inputActions;
    }

    public void SetIsDragging(bool value)
    {
        isDragging = value;
    }

    private void OnEnable()
    {
        inputAction.Player.Attack.started += ctx => OnLeftClickPressed();
        inputAction.Player.Attack.canceled += ctx => OnLeftClickReleased();

        inputAction.Player.Enable();
    }

    private void OnDisable()
    {
        inputAction.Player.Attack.started -= ctx => OnLeftClickPressed();
        inputAction.Player.Attack.canceled -= ctx => OnLeftClickReleased();

        inputAction.Player.Disable();
    }

    private void OnLeftClickPressed()
    {
        if (!allowDragAndDrop)
            return;

        Vector2 mouseWorldPosition =
            Camera.main.ScreenToWorldPoint(
            Mouse.current.position.ReadValue()
        );

        RaycastHit2D hit = Physics2D.Raycast(mouseWorldPosition, Vector2.zero);

        if (hit.collider != null && hit.collider.TryGetComponent(out IDragAndDrop draggable))
        {
            selectedDraggable = draggable;
            draggable.Drag();
        }
    }

    private void OnLeftClickReleased()
    {
        if (!allowDragAndDrop)
            return;

        if (selectedDraggable != null)
        {
            selectedDraggable.Drop();
            selectedDraggable = null;
        }
    }

    public void SetAllowDragAndDrop(bool value)
    {
        allowDragAndDrop = value;
    }
}