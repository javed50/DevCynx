using UnityEngine;

public class BallMovement : MonoBehaviour
{
    private Rigidbody rb;

    [Header("Movement Settings")]
    public float moveSpeed = 10f;
    public float jumpForce = 5f;
    public float bouncyJumpMultiplier = 1.5f;

    private bool isGrounded;
    private bool onBouncySurface;
    private int moveDirection = 0; 

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Move continuously while button held
        if (moveDirection != 0)
        {
            Vector3 vel = rb.linearVelocity;
            vel.x = moveDirection * moveSpeed;
            rb.linearVelocity = vel;
        }

        // Optional PC test
        if (Input.GetKey(KeyCode.A)) moveDirection = -1;
        else if (Input.GetKey(KeyCode.D)) moveDirection = 1;
        else if (Input.GetKeyUp(KeyCode.A) || Input.GetKeyUp(KeyCode.D)) moveDirection = 0;

        if (Input.GetKey(KeyCode.W)) Jump();
    }

 //Btns 
    public void MoveLeftDown() => moveDirection = -1;
    public void MoveRightDown() => moveDirection = 1;
    public void StopMove() => moveDirection = 0;

    public void Jump()
    {
        if (isGrounded)
        {
            float finalJump = jumpForce;
            if (onBouncySurface)
                finalJump *= bouncyJumpMultiplier;

            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            rb.AddForce(Vector3.up * finalJump, ForceMode.Impulse);
            isGrounded = false;
        }
    }
        //Colision Handling
    void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            isGrounded = true;
            onBouncySurface = false;
        }
        else if (collision.collider.CompareTag("Bouncy"))
        {
            isGrounded = true;
            onBouncySurface = true;
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.collider.CompareTag("Ground") || collision.collider.CompareTag("Bouncy"))
        {
            isGrounded = false;
            onBouncySurface = false;
        }
    }
}
