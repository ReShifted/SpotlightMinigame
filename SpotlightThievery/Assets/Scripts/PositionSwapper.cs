using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PositionSwapper : MonoBehaviour
{
    public Color flashColor = Color.cyan;
    public Color flashEmission = new Color(0f, 1.5f, 2f);
    public float flashDuration = 0.2f;

    [SerializeField] private float TimeToDestroy = 5f;
    [SerializeField] private float timer;

    private GameObject ignoredPlayer;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (other.gameObject == ignoredPlayer)
        {
            ignoredPlayer = null;
            return;
        }

        TempBenPlayerboolcheck triggerState = other.GetComponent<TempBenPlayerboolcheck>();
        if (triggerState != null && triggerState.safeForNextRound) return;
        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
        List<GameObject> candidates = new List<GameObject>();
        foreach (GameObject p in players)
        {
            if (p == other.gameObject) continue;

            TempBenPlayerboolcheck state = p.GetComponent<TempBenPlayerboolcheck>();
            if (state != null && (state.safeForNextRound || state.isEliminated)) continue;

            candidates.Add(p);
        }

        if (candidates.Count == 0) return;
        GameObject randomPlayer = candidates[Random.Range(0, candidates.Count)];
        Vector3 tempPosition = other.transform.position;
        other.transform.position = randomPlayer.transform.position;
        randomPlayer.transform.position = tempPosition;
        StartFlash(other.gameObject);
        StartFlash(randomPlayer);
        ignoredPlayer = randomPlayer;
        Destroy(gameObject);
    }
    private void StartFlash(GameObject player)
    {
        PlayerMovement movement = player.GetComponent<PlayerMovement>();

        if (movement != null && !movement.isStunned)
        {
            movement.StartCoroutine(FlashRoutine(movement, flashColor, flashEmission, flashDuration));
        }
    }
    private static IEnumerator FlashRoutine(PlayerMovement movement, Color color, Color emission, float duration)
    {
        Renderer[] renderers = movement.GetComponentsInChildren<Renderer>();
        Color[] originalColors = new Color[renderers.Length];

        for (int i = 0; i < renderers.Length; i++)
        {
            originalColors[i] = renderers[i].material.color;
        }
        float elapsed = 0f;
        while (elapsed < duration)
        {
            if (movement == null || movement.isStunned) yield break;
            elapsed += Time.deltaTime;
            ApplyFade(renderers, originalColors, color, emission, Mathf.Clamp01(elapsed / duration));
            yield return null;
        }

        ApplyFade(renderers, originalColors, color, emission, 1f);
    }
    private static void ApplyFade(Renderer[] renderers, Color[] originalColors, Color color, Color emission, float t)
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            Material mat = renderers[i].material;
            mat.color = Color.Lerp(color, originalColors[i], t);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", Color.Lerp(emission, Color.black, t));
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