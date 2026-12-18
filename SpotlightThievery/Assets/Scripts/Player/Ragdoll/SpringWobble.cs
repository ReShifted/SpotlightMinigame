using UnityEngine;

public class SpringWobble : MonoBehaviour
{
    public Rigidbody body;
    public float strength = 0.5f;
    public float maxAngle = 30f;
    public float stiffness = 80f;
    public float damping = 8f;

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

        smoothedAccel = Vector3.Lerp(smoothedAccel, accel, 10f * dt);
        Vector3 local = transform.parent.InverseTransformDirection(smoothedAccel);

        Vector3 target = new Vector3(local.z, 0f, -local.x) * strength;
        target = Vector3.ClampMagnitude(target, maxAngle);

        angleVelocity += (stiffness * (target - angle) - damping * angleVelocity) * dt;
        angle += angleVelocity * dt;

        transform.localRotation = restRotation * Quaternion.Euler(angle);
    }
}