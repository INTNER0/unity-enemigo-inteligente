using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputReader : MonoBehaviour
{
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference lookAction;

    public Vector2 Move { get; private set; }
    public Vector2 Look { get; private set; }

    void OnEnable()
    {
        moveAction.action.started += OnMove;
        moveAction.action.performed += OnMove;
        moveAction.action.canceled += OnMove;

        lookAction.action.started += OnLook;
        lookAction.action.performed += OnLook;
        lookAction.action.canceled += OnLook;

        moveAction.action.Enable();
        lookAction.action.Enable();
    }

    void OnDisable()
    {
        moveAction.action.started -= OnMove;
        moveAction.action.performed -= OnMove;
        moveAction.action.canceled -= OnMove;

        lookAction.action.started -= OnLook;
        lookAction.action.performed -= OnLook;
        lookAction.action.canceled -= OnLook;

        moveAction.action.Disable();
        lookAction.action.Disable();

        Move = Vector2.zero;
        Look = Vector2.zero;
    }

    private void OnMove(InputAction.CallbackContext ctx)
    {
        Move = ctx.ReadValue<Vector2>();
    }

    private void OnLook(InputAction.CallbackContext ctx)
    {
        Look = ctx.ReadValue<Vector2>();
    }
}
