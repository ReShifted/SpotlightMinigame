using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    [SerializeField] public float slowDownSpeed = 2f;
    [SerializeField] public float defaultSpeed = 7f;
    public InputActionReference moveActionReference;
    public InputActionReference HammerSmashReference;
    private StunIndicator stunIndicator;


    private InputActionAsset inputAsset;
    public InputAction moveAction;
    private InputAction hammerSmashAction;
    private Rigidbody rb;

    public bool isStunned = false;
    public float stunDuration = 2f;
    private float stunTimer = 0f;
    private float stunImmuneDuration = 3f;
    private float stunImmuneTimer = 0f;

    private float boostMultiplier = 1f;
    private float boostTimer;

    private AudioManager audioManager;

    private float knockbackTimer;

    private attack_hammer attack;
    private PickItemUp item;

    Animator anim;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        EnsureInputInitialized();

        attack = GetComponent<attack_hammer>();
        item = GetComponent<PickItemUp>();
        anim = GetComponent<Animator>();
        stunIndicator = GetComponent<StunIndicator>();
        audioManager = FindAnyObjectByType<AudioManager>();
    }

    private void EnsureInputInitialized()
    {
        if (inputAsset != null) return;

        inputAsset = Instantiate(moveActionReference.asset);
        moveAction = inputAsset.FindAction(moveActionReference.action.id.ToString());
        hammerSmashAction = inputAsset.FindAction(HammerSmashReference.action.id.ToString());
        inputAsset.devices = new ReadOnlyArray<InputDevice>(new InputDevice[0]);
    }

    public void AssignDevice(InputDevice device)
    {
        EnsureInputInitialized();
        var devices = device != null ? new InputDevice[] { device } : new InputDevice[0];
        inputAsset.devices = new ReadOnlyArray<InputDevice>(devices);
    }


    private void OnEnable()
    {
        moveAction?.Enable();
        hammerSmashAction?.Enable();
    }

    private void OnDisable()
    {
        moveAction?.Disable();
        hammerSmashAction?.Disable();
    }



    private void OnDestroy() => Destroy(inputAsset);

    public void SpeedBoost(float multiplier, float duration)
    {
        boostMultiplier = multiplier;
        boostTimer = duration;
    }

    public void Knockback(Vector3 force, float duration)
    {
        knockbackTimer = duration;
        rb.AddForce(force, ForceMode.Impulse);
    }

    private void FixedUpdate()
    {
        if (boostTimer > 0f) boostTimer -= Time.fixedDeltaTime;

        if (isStunned)
        {
            stunTimer -= Time.fixedDeltaTime;
            speed = slowDownSpeed;
            if (stunTimer <= 0f)
            {
                isStunned = false;
                stunImmuneTimer = stunImmuneDuration;
            }

            return;
        }
        else
        {
            speed = defaultSpeed;
        }

        if (stunImmuneTimer > 0f)
        {
            stunImmuneTimer -= Time.fixedDeltaTime;
        }

        if (knockbackTimer > 0f)
        {
            knockbackTimer -= Time.fixedDeltaTime;
            return;
        }

        Vector2 input = moveAction.ReadValue<Vector2>();

        Vector3 movement = new Vector3(input.x, 0f, input.y);
        if (movement.magnitude > 1f)
        {

            movement.Normalize();


        }

        Vector3 velocity = movement * speed * (boostTimer > 0f ? boostMultiplier : 1f);
        rb.linearVelocity = new Vector3(velocity.x, rb.linearVelocity.y, velocity.z);

        if (movement.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movement, Vector3.up);
            rb.rotation = Quaternion.Slerp(rb.rotation, targetRotation, 0.2f);
        }


    }
    private void Update()
    {
        if (stunIndicator != null)
            stunIndicator.SetStunned(isStunned);

        if (hammerSmashAction.WasPressedThisFrame())
        {
            Debug.Log(gameObject.name + " Attack: " + hammerSmashAction.activeControl?.device.displayName);
            HammerAttack();
        }
       

        if (GetComponent<TempBenPlayerboolcheck>().safeForNextRound)
        {
            speed = 0f;
            defaultSpeed = 0f;
            isStunned = false;
            stunImmuneTimer = Mathf.Infinity;

            rb.constraints = RigidbodyConstraints.FreezeAll;
        }
        else
        {
            rb.constraints = RigidbodyConstraints.FreezeRotation;
            defaultSpeed = 5f;
            stunImmuneTimer = 0f;
        }
    }
    public void Stun()
    {
        if (!isStunned && stunImmuneTimer <= 0f)
        {
            isStunned = true;
            stunTimer = stunDuration;
            if (audioManager != null && audioManager.HammerHit != null)
                audioManager.PlaySFX(audioManager.HammerHit);
        }
    }
    private void HammerAttack()
    {
        if (isStunned)
            return;

        if (item.isHammer)
        {
            attack.attack();
        }
    }
}
