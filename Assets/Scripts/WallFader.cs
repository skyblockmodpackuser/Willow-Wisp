using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Put this on the Main Camera. Walls between the camera and the player become
// invisible (their shadows stay) and reappear when they stop blocking the view.
public class WallFader : MonoBehaviour
{
    public Transform target;
    public LayerMask wallMask = ~0;
    public float radius = 0.3f;
    public bool debugLog = false;

    private Renderer[] walls;
    private readonly HashSet<Renderer> blocking = new HashSet<Renderer>();

    void Start()
    {
        // Cache every wall renderer once, including ones on inactive objects (the other level version).
        List<Renderer> list = new List<Renderer>();
        foreach (Renderer r in FindObjectsOfType<Renderer>(true))
        {
            if ((wallMask.value & (1 << r.gameObject.layer)) == 0) continue;
            if (target != null && r.transform.IsChildOf(target)) continue;
            list.Add(r);
        }
        walls = list.ToArray();
    }

    void LateUpdate()
    {
        if (target == null || walls == null) return;

        blocking.Clear();

        Vector3 toCamera = transform.position - target.position;
        RaycastHit[] hits = Physics.SphereCastAll(
        target.position,
        radius,
        toCamera.normalized,
        toCamera.magnitude,
        wallMask,
        QueryTriggerInteraction.Ignore);

        foreach (RaycastHit hit in hits)
        {
            if (hit.transform.IsChildOf(target)) continue;
            if (hit.distance <= 0.01f) continue;

            Renderer r = hit.collider.GetComponent<Renderer>();
            if (r != null) blocking.Add(r);
        }

        // Every wall is set every frame, so nothing can get stuck hidden.
        foreach (Renderer r in walls)
        {
            if (r == null) continue;
            bool hide = blocking.Contains(r);
            r.shadowCastingMode = hide ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.On;
            if (hide && debugLog) Debug.Log("Hiding: " + r.name, r);
        }
    }

    void OnDisable()
    {
        if (walls == null) return;
        foreach (Renderer r in walls)
        {
            if (r != null) r.shadowCastingMode = ShadowCastingMode.On;
        }
    }
}