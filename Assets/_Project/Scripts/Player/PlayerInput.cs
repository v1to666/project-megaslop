using UnityEngine;

[DefaultExecutionOrder(-1000)]
public class PlayerInput : MonoBehaviour
{
    public static PlayerInput Instance {  get; private set; }

    public InputSystem_Actions InputActions { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        InputActions = new InputSystem_Actions();
        InputActions.Enable();
    }

    private void OnDestroy()
    {
        InputActions.Disable();
    }
}
