using UnityEngine;

public class JumpingBean : MonoBehaviour
{
    public float minTimeBetweenJump = 0.5f;
    public float maxTimeBetweenJump = 2f;

    public float minForce = 2.5f;
    public float maxForce = 5f;
    
    public float minTorque = 45f;
    public float maxTorque = 90f;
    
    public string groundTag = "ground";
    public float groundCheckDistance = 0.6f;

    private Rigidbody rb;
    private float nextJumpTime = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        getNextJumpTime();
    }

    void FixedUpdate()
    {
        if (Time.time >= nextJumpTime && IsGrounded())
        {
            float force = Random.Range(minForce, maxForce);
            Vector3 jumpDir = new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(.25f, 1f), Random.Range(-0.5f, 0.5f)).normalized;
            rb.AddForce(jumpDir * force, ForceMode.Impulse);

            float torque = Random.Range(minTorque, maxTorque);
            Vector3 torqueAxis = Random.onUnitSphere;
            rb.AddTorque(torqueAxis * torque, ForceMode.Impulse);

            getNextJumpTime();
        }
    }

    void getNextJumpTime()
    {
        nextJumpTime = Time.time + Random.Range(minTimeBetweenJump, maxTimeBetweenJump);
    }

    bool IsGrounded()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, Vector3.down, out hit, groundCheckDistance))
        {
            if (hit.collider.CompareTag(groundTag))
                return true;
        }
        return false;
    }
}
