using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 6f;
    public float runSpeed = 12f;
    public float crouchSpeed = 3f;
    public float jumpPower = 7f;
    public float gravity = 10f;
    public float turnSpeed = 10f;

    [Header("Camera")]
    [Tooltip("The camera's Y rotation. Movement is aligned to this.")]
    public float cameraYaw = 45f;

    [Header("Crouch")]
    public float crouchHeight = 1f;

    public bool canMove = true;

    private CharacterController controller;
    private float defaultHeight;
    private Vector3 defaultCenter;
    private float verticalVelocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        // Remember whatever you set in the Inspector so crouching can restore it.
        defaultHeight = controller.height;
        defaultCenter = controller.center;
    }

    void Update()
    {
        bool crouching = canMove && Input.GetKey(KeyCode.R);
        bool running = Input.GetKey(KeyCode.LeftShift);
        float speed = crouching ? crouchSpeed : (running ? runSpeed : walkSpeed);

        // Input, clamped so diagonals aren't faster, then rotated to match the camera.
        Vector3 input = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical"));
        input = Vector3.ClampMagnitude(input, 1f);
        Vector3 move = canMove ? Quaternion.Euler(0f, cameraYaw, 0f) * input * speed : Vector3.zero;

        // Gravity and jumping.
        if (controller.isGrounded)
        {
            if (verticalVelocity < 0f) verticalVelocity = -2f; // small push keeps isGrounded reliable
            if (canMove && Input.GetButtonDown("Jump")) verticalVelocity = jumpPower;
        }
        verticalVelocity -= gravity * Time.deltaTime;

        // Crouch: shrink the height and shift the center so the feet stay on the ground.
        float targetHeight = crouching ? crouchHeight : defaultHeight;
        controller.height = targetHeight;
        controller.center = defaultCenter + Vector3.down * ((defaultHeight - targetHeight) / 2f);

        // Face the direction of travel.
        Vector3 flat = new Vector3(move.x, 0f, move.z);
        if (flat.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(flat),
                turnSpeed * Time.deltaTime);
        }

        Vector3 velocity = move + Vector3.up * verticalVelocity;
        controller.Move(velocity * Time.deltaTime);
    }
}