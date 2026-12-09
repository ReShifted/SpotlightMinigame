using UnityEngine;

public class ForceFieldPickup : MonoBehaviour
{
    public float duration = 5f;

    private void OnTriggerEnter(Collider other)
    {
        PlayerMovement player = other.GetComponentInParent<PlayerMovement>();
        if (player == null) return;

        ForceFieldPusher field = player.GetComponentInChildren<ForceFieldPusher>(true);
        if (field == null) return;

        field.Activate(duration);
        Destroy(gameObject);
    }
}