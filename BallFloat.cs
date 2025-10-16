using UnityEngine;

public class BallFloat : MonoBehaviour
{
    private Rigidbody rb;
    private bool isInWater = false;

    [Header("Float Settings")]
    public float floatForce = 8f;        
    public float waterDrag = 3f;         
    public float normalDrag = 0f;         
    public float floatHeightOffset = 0.5f; 

    private float waterLevelY; 

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (isInWater)
        {
            // Calculate depth of ball under water
            float depth = waterLevelY - transform.position.y + floatHeightOffset;

            if (depth > 0f)
            {
                // Apply proportional upward buoyancy
                rb.AddForce(Vector3.up * floatForce * depth, ForceMode.Acceleration);
            }

            rb.linearDamping = waterDrag;
        }
        else
        {
            rb.linearDamping = normalDrag;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Water"))
        {
            isInWater = true;
            // Record current water surface height
            waterLevelY = other.transform.position.y + (other.bounds.size.y / 2f);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Water"))
        {
            isInWater = false;
        }
    }
}
