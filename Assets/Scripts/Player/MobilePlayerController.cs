using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class MobilePlayerController : MonoBehaviour
{
    public Transform cameraPivot;
    public float moveSpeed = 4f;
    public float lookSensitivity = 0.12f;
    public Vector2 MoveInput { get; set; }
    public Vector2 LookInput { get; set; }
    CharacterController controller;
    float pitch;

    void Awake() { controller = GetComponent<CharacterController>(); }

    void Update()
    {
        Vector3 move = transform.right * MoveInput.x + transform.forward * MoveInput.y;
        controller.SimpleMove(move * moveSpeed);
        if (cameraPivot != null)
        {
            pitch = Mathf.Clamp(pitch - LookInput.y * lookSensitivity, -75f, 75f);
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0, 0);
            transform.Rotate(Vector3.up * LookInput.x * lookSensitivity);
        }
    }
}
