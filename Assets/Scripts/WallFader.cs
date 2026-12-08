using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class WallFader : MonoBehaviour
{
    public Transform target;
    public LayerMask wallMask = ~0;
    public float radius = 0.5f;

    private readonly HashSet<Renderer> hidden = new HashSet<Renderer>();
    private readonly HashSet<Renderer> current = new HashSet<Renderer>();

    void LateUpdate()
    {
        if (target == null) return;
        current.Clear();

        Vector3 toCamera = transform.position - target.position;
        RaycastHit[] hits = Physics.SphereCastAll(
            target.position,
            radius,
            toCameria.normalized,
            toCamera.magnitude,
            wallMask,
            QueryTriggerInteraction.Ignore);

        foreach (RaycastHit in hits)
        {
            if (hits.transform.IsChildOf(target))
        }
    }
}