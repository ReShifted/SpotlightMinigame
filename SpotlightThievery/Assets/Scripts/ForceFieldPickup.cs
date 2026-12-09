using UnityEngine;
using System.Collections;

public class ForceFieldPickup : MonoBehaviour
{
    public float forceFieldDuration = 5f;
    public string forceFieldName = "forcefieldRadius";

    private void OnTriggerEnter(Collider other)
    {
        PlayerMovement player = other.GetComponentInParent<PlayerMovement>();
        if (player == null) return;

        GameObject forceField = FindForceField(player);

        forceField.SetActive(true);
        player.StartCoroutine(DeactivateAfterDuration(forceField, forceFieldDuration));
        Destroy(gameObject);
    }

    private GameObject FindForceField(PlayerMovement player)
    {
        Transform[] children = player.GetComponentsInChildren<Transform>(true);

        foreach (Transform child in children)
        {
            if (child.name == forceFieldName)
            {
                return child.gameObject;
            }
        }

        return null;
    }

    private static IEnumerator DeactivateAfterDuration(GameObject forceField, float duration)
    {
        yield return new WaitForSeconds(duration);
        forceField.SetActive(false);
    }
}