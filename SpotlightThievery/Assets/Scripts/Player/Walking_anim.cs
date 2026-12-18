using UnityEngine;

public class Walking_anim : MonoBehaviour
{
    private Animator animator;
    private PlayerMovement playerMovement;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        playerMovement = GetComponent<PlayerMovement>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 input = playerMovement.moveAction.ReadValue<Vector2>();
        if (input.sqrMagnitude > 0.01f)
        {
            animator.SetBool("IsWalking", true);
        }
        else
        {
            animator.SetBool("IsWalking", false);
        }
    }
}
