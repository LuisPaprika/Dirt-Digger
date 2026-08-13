using UnityEngine;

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
    }

    void Start()
    {
        inputActions = new InputSystem_Actions();
        inputActions.Enable();
    }
}
