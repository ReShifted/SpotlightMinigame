using UnityEngine;

public class ForceFieldPusher : MonoBehaviour
{
    public float pushForce = 10f;

    private PlayerMovement owner;

    private void Awake()
    {
        owner = GetComponentInParent<PlayerMovement>();
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerMovement target = other.GetComponentInParent<PlayerMovement>();
        if (target == null || target == owner) return;

        target.Stun();

        Vector3 direction = target.transform.position - transform.position;
        direction.y = 0f;
        target.GetComponent<Rigidbody>().AddForce(direction.normalized * pushForce, ForceMode.Impulse);
    }
}