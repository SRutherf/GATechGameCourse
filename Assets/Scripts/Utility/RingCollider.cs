using UnityEngine;

public class RingCollider : MonoBehaviour
{   public float rampUpTime = 3f;
    
    private Animator animator;
    private bool playerInside = false;
    private bool rampStarted = false;
    private float rampUpStartTime = 0f;
    private float rampDownStartTime = 0f;
    private float progressSpeed = 0f;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
    }

    void OnTriggerEnter(Collider collider)
    {
        if (collider.CompareTag("PlayerGuy"))
        {
            animator.SetBool("RingSpinCollider", true);
            playerInside = true;
            rampUpStartTime = Time.time;
        }
    }

    void OnTriggerExit(Collider collider)
    {
        if (collider.CompareTag("PlayerGuy"))
        {
            animator.SetBool("RingSpinCollider", false);
            playerInside = false;
            rampDownStartTime = Time.time;
            progressSpeed = animator.speed;
        }
    }

    void Update()
    {
        if (playerInside)
        {
            if (!rampStarted)
            {
                rampStarted = true;

            }
            float rampClamp = Mathf.Clamp01((Time.time - rampUpStartTime) / rampUpTime);    
            float speed = 5f * rampClamp;
            animator.speed = speed;
        }
        else
        { 
            if (rampStarted && animator.speed > 0f)
            {
                float rampClamp = Mathf.Clamp01((Time.time - rampDownStartTime) / rampUpTime);
                float speed = progressSpeed * (1f - rampClamp);
                animator.speed = speed;
            }
            else
            {
                animator.speed = 0f;
                progressSpeed = 0f;
                rampStarted = false;
            }
        }
    }
}
