using UnityEngine;
using UnityEngine.InputSystem;

public abstract class IDragAndDrop : MonoBehaviour
{
    public bool canDrag { get; private set; } = true;
    public bool isDragged { get; private set; }
    public event System.Action OnDragCallback;
    public event System.Action OnDropCallback;
    private Vector2 dragOffset;

    public void Drag()
    {
        if (!canDrag) return;

        isDragged = true;
        DragAndDropSystem.Instance.SetIsDragging(true);
        OnDragCallback?.Invoke();

        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        dragOffset = (Vector2)transform.position - mousePos;
    }

    public void Drop()
    {
        isDragged = false;
        DragAndDropSystem.Instance.SetIsDragging(false);
        OnDropCallback?.Invoke();
    }

    public void SetCanDrag(bool value)
    {
        canDrag = value;
    }

    private void Update()
    {
        if (isDragged)
        {
            UpdatePosition();
        }
    }

    public virtual void UpdatePosition()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        transform.position = mousePos + dragOffset;
    }
}
