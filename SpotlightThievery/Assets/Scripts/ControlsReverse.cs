using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class ControlsReverse : MonoBehaviour
{
    public float reverseTime = 5f;

    [SerializeField] private float TimeToDestroy = 5f;
    [SerializeField] private float timer;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMovement picker = other.GetComponent<PlayerMovement>();
            if (picker != null)
            {
                GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
                picker.StartCoroutine(ReverseRoutine(players, other.gameObject));
                Destroy(gameObject);
            }
        }
    }

    private IEnumerator ReverseRoutine(GameObject[] players, GameObject picker)
    {
        foreach (GameObject player in players)
        {
            if (player != picker)
            {
                SetReverse(player, true);
            }
        }
        yield return new WaitForSeconds(reverseTime);
        foreach (GameObject player in players)
        {
            if (player != null && player != picker)
            {
                SetReverse(player, false);
            }
        }
    }
    private void SetReverse(GameObject player, bool reverse)
    {
        InputAction move = player.GetComponent<PlayerMovement>().moveAction;
        for (int i = 0; i < move.bindings.Count; i++)
        {
            if (move.bindings[i].isPartOfComposite) continue;
            if (reverse)
            {
                move.ApplyBindingOverride(i, new InputBinding { overrideProcessors = "invertVector2" });
            }
            else
            {
                move.RemoveBindingOverride(i);
            }
        }
    }

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= TimeToDestroy)
        {
            Destroy(gameObject);
        }
    }
}