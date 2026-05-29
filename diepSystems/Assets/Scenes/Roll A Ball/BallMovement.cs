using UnityEngine;

public class BallMovement : MonoBehaviour
{
    [SerializeField] private BallInputManager input;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Transform ballTransform;


    [Header("Control")]
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float moveForce = 10f;
    [SerializeField] private float groundCheckDistance = 1.0f;

    void Start() {
        input.OnJump += Jump;
    }

    void FixedUpdate() {
        Move();
    }

    private void Move() {
        Vector3 moveDir = new(input.Move.x, 0, input.Move.y);
        rb.AddForce(moveForce * Time.fixedDeltaTime * moveDir);
    }

    private void Jump() {
        if (IsGrounded()) {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    private bool IsGrounded() {
        RaycastHit hit;
        if (Physics.Raycast(ballTransform.position, Vector3.down, out hit, groundCheckDistance)) {
            return hit.collider.TryGetComponent<Ground>(out Ground _) && rb.linearVelocity.y <= 0.1;
        }
        return false;
    }
}
