using UnityEngine;

public class OffStageTrigger : MonoBehaviour
{
    private PlayerMovement playerMovement;
    public GameObject teleportPoint;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerMovement = other.GetComponent<PlayerMovement>();
            if (playerMovement != null)
            {
                playerMovement.Stun();
                other.transform.position = teleportPoint.transform.position;
            }
        }
    }
}
