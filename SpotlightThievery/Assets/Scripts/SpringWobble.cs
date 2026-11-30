using UnityEngine;

public class SpringWobble : MonoBehaviour
{
    public Rigidbody body;           // leave empty to auto-find the parent Rigidbody
    public float strength = 0.5f;    // how much acceleration tilts the part
    public float maxAngle = 30f;     // clamp, in degrees
    public float stiffness = 80f;    // higher = snappier return
    public float damping = 8f;       // higher = less bounce

    private Quaternion restRotation;
    private Vector3 angle, angleVelocity, lastVelocity, smoothedAccel;

    void Start()
    {
        restRotation = transform.localRotation;
        if (body == null) body = GetComponentInParent<Rigidbody>();
    }

    void LateUpdate()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f) return;

        Vector3 velocity = body.linearVelocity;
        Vector3 accel = (velocity - lastVelocity) / dt;
        lastVelocity = velocity;

        // smooth out the spikes from setting velocity directly
        smoothedAccel = Vector3.Lerp(smoothedAccel, accel, 10f * dt);

        // acceleration in the parent's local space
        Vector3 local = transform.parent.InverseTransformDirection(smoothedAccel);

        // limb lags behind the movement (flip signs if it swings the wrong way)
        Vector3 target = new Vector3(local.z, 0f, -local.x) * strength;
        target = Vector3.ClampMagnitude(target, maxAngle);

        // damped spring toward the target tilt
        angleVelocity += (stiffness * (target - angle) - damping * angleVelocity) * dt;
        angle += angleVelocity * dt;

        transform.localRotation = restRotation * Quaternion.Euler(angle);
    }
}