using System.Collections;
using UnityEngine;

public class StunIndicator : MonoBehaviour
{
    [SerializeField] private Color stunColor = Color.red;
    [SerializeField] private bool useEmission = true;
    [SerializeField] private Color emissionColor = new Color(2f, 0f, 0f);
    [SerializeField] private float stunnedYScale = 0.4f;
    [SerializeField] private float stunnedXScale = 1.5f;
    [SerializeField] private float stunnedZScale = 1.5f;
    [SerializeField] private float stunnedColliderHeight = 0.3f;
    [SerializeField] public float stunEndLift = 2f;
    [SerializeField] private float flashDuration = 0.2f;

    private Material[] materials;
    private Color[] originalColors;
    private Vector3 originalScale;
    private CapsuleCollider capsule;
    private Rigidbody rb;
    private float originalHeight;
    private float originalRadius;
    private Vector3 originalCenter;
    private bool isStunned;
    private Coroutine flashRoutine;

    private void Awake()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        materials = new Material[renderers.Length];
        originalColors = new Color[renderers.Length];
        originalScale = transform.localScale;
        rb = GetComponent<Rigidbody>();

        capsule = GetComponent<CapsuleCollider>();
        if (capsule != null)
        {
            originalHeight = capsule.height;
            originalRadius = capsule.radius;
            originalCenter = capsule.center;
        }

        for (int i = 0; i < renderers.Length; i++)
        {
            materials[i] = renderers[i].material;
            originalColors[i] = materials[i].color;
        }
    }

    public void SetStunned(bool stunned)
    {
        if (stunned == isStunned) return;
        isStunned = stunned;

        if (stunned)
        {
            transform.localScale = new Vector3(stunnedXScale, stunnedYScale, stunnedZScale);
        }
        else
        {
            transform.localScale = originalScale;
        }

        if (capsule != null)
        {
            if (stunned)
            {
                float worldRadius = Mathf.Min(
                    originalRadius * Mathf.Max(originalScale.x, originalScale.z),
                    stunnedColliderHeight / 2f);

                float localRadius = worldRadius / Mathf.Max(stunnedXScale, stunnedZScale);
                float localHeight = stunnedColliderHeight / stunnedYScale;
                float bottom = originalCenter.y - originalHeight / 2f;

                capsule.radius = localRadius;
                capsule.height = localHeight;
                capsule.center = new Vector3(originalCenter.x, bottom + localHeight / 2f, originalCenter.z);
            }
            else
            {
                capsule.radius = originalRadius;
                capsule.height = originalHeight;
                capsule.center = originalCenter;
            }
        }

        if (!stunned)
        {
            if (rb != null)
                rb.position += Vector3.up * stunEndLift;
            else
                transform.position += Vector3.up * stunEndLift;
        }

        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
            flashRoutine = null;
        }

        if (stunned)
            flashRoutine = StartCoroutine(FlashRoutine());
        else
            ApplyFade(1f);
    }

    private IEnumerator FlashRoutine()
    {
        float elapsed = 0f;

        while (elapsed < flashDuration)
        {
            elapsed += Time.deltaTime;
            ApplyFade(Mathf.Clamp01(elapsed / flashDuration));
            yield return null;
        }

        ApplyFade(1f);
        flashRoutine = null;
    }

    private void ApplyFade(float t)
    {
        for (int i = 0; i < materials.Length; i++)
        {
            Material mat = materials[i];
            mat.color = Color.Lerp(stunColor, originalColors[i], t);

            if (useEmission)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", Color.Lerp(emissionColor, Color.black, t));
            }
        }
    }
}