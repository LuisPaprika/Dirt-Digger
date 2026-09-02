using UnityEngine;
using UnityEngine.InputSystem;

public class DragAndDropSystem : MonoBehaviour
{
    public static DragAndDropSystem Instance { get; private set; }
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

        Collider2D[] hits = Physics2D.OverlapPointAll(mouseWorldPosition);

        foreach (Collider2D hit in hits)
        {
            if (hit.TryGetComponent(out IDragAndDrop draggable))
            {
                selectedDraggable = draggable;

                draggable.Drag();
            }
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