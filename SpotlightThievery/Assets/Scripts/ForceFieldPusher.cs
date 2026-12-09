using UnityEngine;

public class ForceFieldPusher : MonoBehaviour
{
    public float pushForce = 10f;

    private PlayerMovement owner;

    private void Awake()
    {
        owner = GetComponentInParent<PlayerMovement>();
        GetComponent<SphereCollider>().enabled = false;
    }

    public void Activate(float duration)
    {
        CancelInvoke();
        GetComponent<SphereCollider>().enabled = true;
        Invoke("Deactivate", duration);
    }

    private void Deactivate()
    {
        GetComponent<SphereCollider>().enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerMovement target = other.GetComponentInParent<PlayerMovement>();
        if (target == null || target == owner) return;

        target.Stun();

        Vector3 dir = target.transform.position - transform.position;
        dir.y = 0f;
        target.GetComponent<Rigidbody>().AddForce(dir.normalized * pushForce, ForceMode.Impulse);
    }
}