using UnityEngine;

public class PositionSwapper : MonoBehaviour
{
    private GameObject ignoredPlayer;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (other.gameObject == ignoredPlayer)
        {
            ignoredPlayer = null;
            return;
        }

        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
        if (players.Length < 2) return;

        GameObject randomPlayer = other.gameObject;
        while (randomPlayer == other.gameObject)
        {
            randomPlayer = players[Random.Range(0, players.Length)];
        }

        Vector3 tempPosition = other.transform.position;
        other.transform.position = randomPlayer.transform.position;
        randomPlayer.transform.position = tempPosition;

        ignoredPlayer = randomPlayer;
        Destroy(gameObject);
    }
}