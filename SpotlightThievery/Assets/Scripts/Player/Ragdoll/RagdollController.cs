using UnityEngine;

public class RagdollController : MonoBehaviour
{
    [Header("Hierarchy References")]
    [SerializeField] private GameObject daveRedRoot; // Drag Dave_red here
    [SerializeField] private Transform ragdollBody;  // Drag Dave_red/body here

    private Rigidbody rootRb;
    private Collider rootCollider;
    private Animator anim;

    private Rigidbody[] limbRigidbodies;
    private Collider[] limbColliders;
    private SpringWobble[] wobbleScripts;

    private Vector3[] initialLocalPositions;
    private Quaternion[] initialLocalRotations;

    void Awake()
    {
        rootRb = GetComponent<Rigidbody>();
        rootCollider = GetComponent<Collider>();
        anim = GetComponent<Animator>();

        limbRigidbodies = daveRedRoot.GetComponentsInChildren<Rigidbody>();
        limbColliders = daveRedRoot.GetComponentsInChildren<Collider>();
        wobbleScripts = daveRedRoot.GetComponentsInChildren<SpringWobble>();

        // Ensure all SpringWobble scripts track Player1's root Rigidbody, not the limb's own Rigidbody
        foreach (SpringWobble wobble in wobbleScripts)
        {
            wobble.body = rootRb;
        }

        // Save starting pose so limbs snap back neatly when getting up
        initialLocalPositions = new Vector3[limbRigidbodies.Length];
        initialLocalRotations = new Quaternion[limbRigidbodies.Length];
        for (int i = 0; i < limbRigidbodies.Length; i++)
        {
            initialLocalPositions[i] = limbRigidbodies[i].transform.localPosition;
            initialLocalRotations[i] = limbRigidbodies[i].transform.localRotation;
        }

        SetRagdoll(false);
    }

    public void SetRagdoll(bool active, Vector3 knockbackForce = default)
    {
        if (!active)
        {
            // Move Player1 to where the fallen body ended up before standing back up
            if (ragdollBody != null)
            {
                transform.position = new Vector3(ragdollBody.position.x, transform.position.y, ragdollBody.position.z);
            }
        }

        // 1. Toggle root Player1 physics & Animator
        if (anim != null) anim.enabled = !active;
        if (rootCollider != null) rootCollider.enabled = !active;
        if (rootRb != null)
        {
            rootRb.isKinematic = active;
            if (!active)
            {
                rootRb.linearVelocity = Vector3.zero;
                rootRb.angularVelocity = Vector3.zero;
            }
        }

        // 2. Toggle Dave_red limb physics
        for (int i = 0; i < limbRigidbodies.Length; i++)
        {
            Rigidbody rb = limbRigidbodies[i];
            rb.isKinematic = !active;

            if (active)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                if (knockbackForce != Vector3.zero)
                {
                    rb.AddForce(knockbackForce, ForceMode.Impulse);
                }
            }
            else
            {
                // Reset limb positions back to normal pose
                rb.transform.localPosition = initialLocalPositions[i];
                rb.transform.localRotation = initialLocalRotations[i];
            }
        }

        // 3. Toggle Dave_red limb colliders
        foreach (Collider col in limbColliders)
        {
            col.enabled = active;
        }

        // 4. Toggle SpringWobble scripts (after resetting limb transforms)
        foreach (SpringWobble wobble in wobbleScripts)
        {
            wobble.enabled = !active;
        }
    }
}
