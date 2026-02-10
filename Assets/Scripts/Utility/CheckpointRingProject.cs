using System.Collections.Generic;
using UnityEngine;

public class CheckpointRingProject : MonoBehaviour
{
    public Transform target;
    public bool facePlayer;

    public int ringCount;
    public float distance;

    public float minScale;
    public float maxScale;

    public Vector3 facingAxis;

    private readonly List<Transform> dupes = new List<Transform>();

    void OnDisable()
    {
        CleanupDupes();
    }

    void LateUpdate()
    {
        if (target == null) return;

        int total = Mathf.Max(1, ringCount);
        EnsureDupeCount(total - 1);

        Vector3 originPos = transform.position;

        Vector3 flatToTarget = target.position - originPos;
        flatToTarget.y = 0f;

        float distToPlayer = flatToTarget.magnitude;

        if (distToPlayer < 1e-4f)
            flatToTarget = transform.forward;

        Vector3 dir = flatToTarget.normalized;

        Quaternion ringRot = transform.rotation;

        if (facePlayer)
        {
            Vector3 axis = facingAxis.sqrMagnitude > 1e-6f ? facingAxis.normalized : Vector3.up;

            Quaternion faceRot = Quaternion.FromToRotation(axis, Vector3.forward);
            Quaternion yaw = Quaternion.LookRotation(dir, Vector3.up);
            ringRot = yaw * faceRot;
        }

        float tVis = (distance <= 1e-4f) ? 1f : Mathf.Clamp01(distToPlayer / distance);
        int visibleCount = Mathf.Clamp(Mathf.FloorToInt(1 + tVis * (total - 1)), 1, total);

        for (int i = 0; i < total; i++)
        {
            Transform ringTf = (i == 0) ? transform : dupes[i - 1];

            bool visible = i < visibleCount;
            SetVisible(ringTf, visible);
            if (!visible) continue;

            float t = (total == 1) ? 0f : (float)i / (total - 1);

            ringTf.position = originPos + dir * (t * distance);

            float s = Mathf.Lerp(minScale, maxScale, t);
            ringTf.localScale = Vector3.one * s;

            if (facePlayer)
                ringTf.rotation = ringRot;
        }
    }

    static void SetVisible(Transform t, bool visible)
    {
        var renderers = t.GetComponentsInChildren<Renderer>(true);
        for (int i = 0; i < renderers.Length; i++)
            renderers[i].enabled = visible;
    }

    void EnsureDupeCount(int needed)
    {
        for (int i = dupes.Count - 1; i >= needed; i--)
        {
            if (dupes[i] != null)
            {
                #if UNITY_EDITOR
                    if (!Application.isPlaying) DestroyImmediate(dupes[i].gameObject);
                    else Destroy(dupes[i].gameObject);
                #else
                    Destroy(dupes[i].gameObject);
                #endif
            }
            dupes.RemoveAt(i);
        }

        while (dupes.Count < needed)
        {
            GameObject go = Instantiate(gameObject, transform.parent);
            go.name = $"{gameObject.name}_{dupes.Count + 1}";

            var script = go.GetComponent<CheckpointRingProject>();
            if (script != null) script.enabled = false;

            dupes.Add(go.transform);
        }
    }

    void CleanupDupes()
    {
        for (int i = dupes.Count - 1; i >= 0; i--)
        {
            if (dupes[i] != null)
            {
                #if UNITY_EDITOR
                    if (!Application.isPlaying) DestroyImmediate(dupes[i].gameObject);
                    else Destroy(dupes[i].gameObject);
                #else
                    Destroy(dupes[i].gameObject);
                #endif
            }
        }
        dupes.Clear();
    }
}
