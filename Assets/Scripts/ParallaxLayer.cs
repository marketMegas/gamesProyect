using UnityEngine;

[ExecuteAlways]
public class ParallaxLayer : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField, Range(0f, 1f)] private float parallaxFactor = 0.5f;

    private Vector3 startPosition;
    private Vector3 targetStartPosition;
    private bool initialized;

    private void OnEnable()
    {
        CacheStart();
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        CacheStart();
    }

    public void SetFactor(float factor)
    {
        parallaxFactor = factor;
    }

    public void CacheStart()
    {
        startPosition = transform.position;
        targetStartPosition = target != null ? target.position : Vector3.zero;
        initialized = true;
    }

    private void LateUpdate()
    {
        if (target == null || !initialized)
            return;

        Vector3 delta = target.position - targetStartPosition;
        transform.position = startPosition + new Vector3(delta.x * parallaxFactor, delta.y * parallaxFactor, 0f);
    }
}
