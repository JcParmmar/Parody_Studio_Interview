using UnityEngine;
using UnityEngine.InputSystem;

public class InputSystem : MonoBehaviour
{
    public static InputSystem Instance;

    private void Awake()
    {
        if (Instance && Instance != this) Destroy(this);
        else Instance = this;
    }

    public Vector2 MovementInput { get; private set; }
    public Vector2 GravityInput { get; private set; }
    public Vector2 LookInput { get; private set; }
    public bool JumpInput { get; private set; }
    public bool EnterKeyInput { get; private set; }
    public bool EscKeyInput { get; private set; }
    
    
    public void GetMovementInput(InputAction.CallbackContext context)
    {
        MovementInput = context.ReadValue<Vector2>();
    }

    public void GetGravityInput(InputAction.CallbackContext context)
    {
        GravityInput = context.ReadValue<Vector2>();
    }
    
    public void GetMouseInput(InputAction.CallbackContext context)
    {
        LookInput = context.ReadValue<Vector2>().normalized;
    }
    
    public void GetJumpInput(InputAction.CallbackContext context)
    {
        JumpInput = context.ReadValueAsButton();
    }
    
    public void GetEnterKeyInput(InputAction.CallbackContext context)
    {
        EnterKeyInput = context.ReadValueAsButton();
    }
    
    public void GetEscKeyInput(InputAction.CallbackContext context)
    {
        EscKeyInput = context.ReadValueAsButton();
    }
}