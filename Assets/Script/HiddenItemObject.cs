using UnityEngine;

public class HiddenItemObject : MonoBehaviour
{
    public HiddenItemData data;

    public void Setup(HiddenItemData itemData)
    {
        data = itemData;

        GetComponent<SpriteRenderer>().sprite = data.sprite;
    }
}