using UnityEngine;

public class MobileMovement : MonoBehaviour
{
    private Rigidbody rb;

    [Header("Movement Settings")]
    public float moveForce = 10f;
    public float jumpForce = 5f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundRadius = 0.3f;
    private bool isGrounded;

    private bool moveLeft, moveRight;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Ground check using tag “Ground”
        isGrounded = Physics.CheckSphere(groundCheck.position, groundRadius, LayerMask.GetMask("Default"));

        // Continuous movement
        if (moveLeft)
            rb.AddForce(Vector3.left * moveForce * Time.deltaTime, ForceMode.VelocityChange);

        if (moveRight)
            rb.AddForce(Vector3.right * moveForce * Time.deltaTime, ForceMode.VelocityChange);
    }

    // --- Button Events ---
    public void MoveLeftDown() => moveLeft = true;
    public void MoveLeftUp() => moveLeft = false;

    public void MoveRightDown() => moveRight = true;
    public void MoveRightUp() => moveRight = false;

    public void Jump()
    {
        if (isGrounded)
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }
}
