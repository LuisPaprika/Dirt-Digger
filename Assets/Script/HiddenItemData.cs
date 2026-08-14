using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Hidden Item")]
public class HiddenItemData : ScriptableObject
{
    public Sprite sprite;
    public int value;

    [Min(1)]
    public int width = 5;

    [Min(1)]
    public int height = 5;

    public List<bool> shape = new();

    public bool GetCell(int x, int y)
    {
        return shape[y * width + x];
    }

    public void SetCell(int x, int y, bool value)
    {
        shape[y * width + x] = value;
    }

    public void Resize()
    {
        int size = width * height;

        while (shape.Count < size)
            shape.Add(false);

        while (shape.Count > size)
            shape.RemoveAt(shape.Count - 1);
    }
}