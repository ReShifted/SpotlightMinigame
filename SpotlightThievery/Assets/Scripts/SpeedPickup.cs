using UnityEngine;

public class SpeedPickup : MonoBehaviour
{
    public float multiplier = 2f;
    public float duration = 5f;

    private void OnTriggerEnter(Collider other)
    {
        var player = other.GetComponentInParent<PlayerMovement>();
        if (player == null) return;

        player.SpeedBoost(multiplier, duration);
        Destroy(gameObject);
    }
}
