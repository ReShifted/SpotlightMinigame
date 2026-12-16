using UnityEngine;

public class ForceFieldPusher : MonoBehaviour
{
    public float pushForce = 10f;
    public float knockbackDuration = 0.3f;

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
        if (other.CompareTag("Player") && other.gameObject != owner.gameObject)
        {
            PlayerMovement playerMovement = other.GetComponent<PlayerMovement>();
            if (playerMovement != null)
            {
                Vector3 dir = other.transform.position - transform.position;
                dir.y = 0f;
                playerMovement.Knockback(dir.normalized * pushForce, knockbackDuration);
            }
        }
    }
}