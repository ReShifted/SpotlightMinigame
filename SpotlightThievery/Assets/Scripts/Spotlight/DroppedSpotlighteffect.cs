using UnityEngine;

public class DroppedSpotlighteffect : MonoBehaviour
{
    public float knockbackForce = 10f;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerMovement playerMovement = collision.gameObject.GetComponent<PlayerMovement>();
            Rigidbody playerRb = collision.gameObject.GetComponent<Rigidbody>();

            if (playerMovement != null && playerRb != null)
            {
                playerMovement.Stun();
                Vector3 knockbackDirection = (collision.transform.position - transform.position).normalized;
                playerRb.AddForce(knockbackDirection * knockbackForce * 3, ForceMode.Impulse);
            }
        }
    }
}
