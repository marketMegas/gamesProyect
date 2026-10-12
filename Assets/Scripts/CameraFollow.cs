using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 0f, -10f);
    [SerializeField] private float smoothSpeed = 6f;
    [SerializeField] private bool followX = true;
    [SerializeField] private bool followY = true;

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        Vector3 current = transform.position;
        Vector3 desired = new Vector3(
            followX ? target.position.x + offset.x : current.x,
            followY ? target.position.y + offset.y : current.y,
            offset.z);

        transform.position = Vector3.Lerp(current, desired, smoothSpeed * Time.deltaTime);
    }
}
