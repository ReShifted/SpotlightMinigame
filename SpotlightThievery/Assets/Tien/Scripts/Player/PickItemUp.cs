using UnityEngine;
using UnityEngine.AI;

public class PickItemUp : MonoBehaviour
{
    [SerializeField] public bool isHammer; // Flag to indicate if this pickup is a hammer
    [SerializeField] private float HammerTime = 5f;
    [SerializeField] private float timer;

    [SerializeField] public bool isCrowbar; // Flag to indicate if this pickup is a crowbar
    [SerializeField] private float crowbarTime = 5f;
    [SerializeField] private float crowbarTimer;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        isHammer = false; // Initialize the flag to false
        timer   = 0f;
         // Set the agent's radius to a smaller value

        isCrowbar = false; // Initialize the flag to false
        crowbarTimer = 0; // Set the duration for the crowbar effect
    }

    // Update is called once per frame
    void Update()
    {
        if (isHammer)
        {
            timer += Time.deltaTime;
            if (timer >= HammerTime)
            {
                isHammer = false;
                timer = 0f;
            }
        }
        if (isCrowbar)
        {
            crowbarTimer += Time.deltaTime;
            if (crowbarTimer >= crowbarTime)
            {
                isCrowbar = false;
                crowbarTimer = 0f;
            }
        }

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Hammer"))
        {
            isHammer = true;
            isCrowbar = false; // Ensure crowbar is not active when hammer is picked up
        }
        else if (other.CompareTag("Crowbar"))
        {
            // Handle crowbar pickup logic here
            isCrowbar = true;
            isHammer = false; // Ensure hammer is not active when crowbar is picked up
        }
    }

    public void hammerSmash()
    {
        
        if (isHammer )
        {
            //play smash animation
            //play sound effect
            //stun();
            isHammer = false;
        }

    }

}
