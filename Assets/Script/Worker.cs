using UnityEngine;

public class Worker : IDragAndDrop
{
    void Start()
    {
        OnDropCallback += assignToDiggingZone;
    }

    private void assignToDiggingZone()
    {
        // DiggingZone closestDiggingZone = FindClosestDiggingZone();
        // if (closestDiggingZone != null)
        // {
        //     // Assign the worker to the closest digging zone
        //     // You can implement your own logic here to handle the assignment
        //     Debug.Log($"Worker assigned to Digging Zone at position: {closestDiggingZone.transform.position}");
        // }
    }

}
