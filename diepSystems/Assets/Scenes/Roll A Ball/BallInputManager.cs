using UnityEngine;
using UnityEngine.InputSystem;

public class BallInputManager : MonoBehaviour
{
    private BallActionMap _inputs;

    // EVENTS
    public event System.Action OnJump;

    // PROPERTIES
    public Vector2 Move => _inputs.Ball.Move.ReadValue<Vector2>();
    public Vector2 Look => _inputs.Ball.Look.ReadValue<Vector2>();


    void Awake() {
        _inputs = new BallActionMap();

    }
    void Start() {
        _inputs.Enable();    
    }

    void OnEnable() {
        _inputs.Ball.Jump.performed += OnJumpPerformed;
    }

    void OnDisable() {
        _inputs.Ball.Jump.performed -= OnJumpPerformed;
        _inputs.Dispose();
    }

    private void OnJumpPerformed(InputAction.CallbackContext _) => OnJump?.Invoke();
}
