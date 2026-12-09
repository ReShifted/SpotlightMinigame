using UnityEngine;

public class CrowbarHit : MonoBehaviour
{
    public float multiplier = 0.5f;
    public float duration = 5f;

    private void OnTriggerEnter(Collider other)
    {
        var player = other.GetComponentInParent<PlayerMovement>();
        if (player == null) return;
        player.SpeedBoost(multiplier, duration);
        Destroy(gameObject);
    }
}