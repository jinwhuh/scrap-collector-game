using UnityEngine;

// Follows the target from a fixed overhead angle.
public class OverheadCamera : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] Vector3 offset = new Vector3(0f, 18f, -9f);
    [SerializeField] float smoothTime = 0.15f;

    Vector3 velocity;

    // Snap straight to the player's (randomized) start spot; smoothing needs time to run,
    // and time is frozen behind the start screen.
    void Start() => SnapToTarget();

    public void SnapToTarget()
    {
        if (target == null) return;
        transform.position = target.position + offset;
        transform.LookAt(target.position);
        velocity = Vector3.zero;
    }

    void LateUpdate()
    {
        if (target == null) return;
        Vector3 desired = target.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime);
        transform.LookAt(target.position);
    }
}
