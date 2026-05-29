using UnityEngine;

public class BallCamera : MonoBehaviour
{
    [SerializeField] private BallInputManager input;
    [SerializeField] private Transform ball;
    [SerializeField] private Transform cam;
    private float zOffset;
    private float yOffset;

    void Start() {
        zOffset = cam.localPosition.z;
        yOffset = cam.localPosition.y;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update() {
        CameraToPlayer();
        CamLook();
    }

    private void CamLook() {
        Vector3 lookDir = input.Look.normalized;
        Vector3 targetRotation = new (lookDir.y, lookDir.x, 0);
        Quaternion test = Quaternion.Euler(targetRotation);
        cam.rotation *= test.normalized;
        //cam.eulerAngles.z = 0;
    }

    /// <summary>
    /// Ensures the camera stays behind the player (modified by the offset values)
    /// </summary>
    void CameraToPlayer() {
        // TODO: bro stupid jank a$$ solution how make camera not roll with ball ;__;
        cam.position = new(ball.position.x, ball.position.y + yOffset, ball.position.z + zOffset);
    }
}
