using UnityEngine;
using UnityEngine.InputSystem;

public class BasicPush : MonoBehaviour
{
    public InputActionReference pushActionReference;
    public float pushForce = 5f;
    public float cooldown = 3f;

    private InputAction pushAction;
    private PickItemUp item;
    private Collider hitbox;
    private float nextPushTime = 0f;

    private void Start()
    {
        PlayerMovement player = GetComponentInParent<PlayerMovement>();
        item = GetComponentInParent<PickItemUp>();
        hitbox = GetComponent<Collider>();
        InputActionAsset inputAsset = player.moveAction.actionMap.asset;
        pushAction = inputAsset.FindAction(pushActionReference.action.id.ToString());
        pushAction.Enable();
    }

    private void OnEnable()
    {
        pushAction?.Enable();
    }
    private void OnDisable()
    {
        pushAction?.Disable();
    }
    private void Update()
    {
        if (pushAction.WasPressedThisFrame())
        {
            Push();
        }
    }
    public void Push()
    {
        if (item != null && item.isHammer)
            return;

        if (Time.time < nextPushTime)
            return;
        nextPushTime = Time.time + cooldown;
        foreach (Collider other in Physics.OverlapBox(hitbox.bounds.center, hitbox.bounds.extents))
        {
            if (other.transform.root == transform.root)
                continue;

            Rigidbody otherRb = other.GetComponent<Rigidbody>();
            PlayerMovement player = other.GetComponent<PlayerMovement>();

            if (otherRb != null)
            {
                Vector3 dir = other.transform.position - transform.position;
                dir.y = 0f;
                Vector3 force = dir.normalized * pushForce;

                if (player != null)
                    player.Knockback(force, 0.2f);
                else
                    otherRb.AddForce(force, ForceMode.Impulse);
            }
        }
    }
}