using UnityEngine;

public class CheckpointRingScale : MonoBehaviour
{
    public Transform target;
    public bool facePlayer;

    public float distStopScaling;
    public float distStartScaling;
    public float minScale;
    public float maxScale;

    public Vector3 facingAxis;

    void LateUpdate()
    {
        if (target == null) return;

        if (facePlayer)
        {
            Vector3 distToTarget = target.position - transform.position;
            distToTarget.y = 0f;

            if (distToTarget.sqrMagnitude > 1e-6f)
            {
                Vector3 dir = distToTarget.normalized;
                float yRotation = Quaternion.LookRotation(dir, Vector3.up).eulerAngles.y;
                float zRotation = transform.localRotation.eulerAngles.z; // ignore z so the z-rotation animation can trigger.
                transform.rotation = Quaternion.Euler(0f, yRotation, zRotation);
            }
        }

        float dist = Vector3.Distance(transform.position, target.position);
        float normalDist = Mathf.InverseLerp(distStartScaling, distStopScaling, dist);
        float normalScale = Mathf.Lerp(maxScale, minScale, normalDist);
        transform.localScale = Vector3.one * normalScale;
    }
    
}
