using UnityEngine;
using UnityEngine.InputSystem;

public abstract class IDragAndDrop : MonoBehaviour
{
    public bool isDragging { get; private set; }
    public event System.Action OnDragCallback;
    public event System.Action OnDropCallback;
    private Vector2 dragOffset;

    public void Drag()
    {
        isDragging = true;
        OnDragCallback?.Invoke();

        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        dragOffset = (Vector2)transform.position - mousePos;
    }

    public void Drop()
    {
        isDragging = false;
        OnDropCallback?.Invoke();
    }

    private void Update()
    {
        if (isDragging)
        {
            UpdatePosition();
        }
    }

    private void UpdatePosition()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        transform.position = mousePos + dragOffset;
    }
}
