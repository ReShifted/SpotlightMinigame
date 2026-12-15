using UnityEngine;

public class ForceFieldPusher : MonoBehaviour
{
    public float pushForce = 10f;



    private void Awake()
    {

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

    private void OnTriggerStay(Collider other)
    {
        Rigidbody playerRb = other.GetComponent<Rigidbody>();

        if(other.CompareTag("Player"))
        {
            Vector3 pushDirection = (other.transform.position - transform.position).normalized;
            playerRb.AddForce(pushDirection * pushForce * 3, ForceMode.Force);
        }

    }
}