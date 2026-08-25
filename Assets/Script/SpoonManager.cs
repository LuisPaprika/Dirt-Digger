using UnityEngine;

public class SpoonManager : MonoBehaviour
{
    public static SpoonManager Instance { get; private set; }
    private GameObject[] spoonObjects;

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
    }

    
}
