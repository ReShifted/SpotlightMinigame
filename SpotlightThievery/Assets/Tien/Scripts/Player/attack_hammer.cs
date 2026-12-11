using UnityEngine;
using UnityEngine.InputSystem;

public class attack_hammer : MonoBehaviour
{
    //[SerializeField] private GameObject hammerRange;
    [SerializeField] private GameObject hammer;
    [SerializeField] private GameObject crowBar;
    

    [SerializeField] private GameObject player;
    [SerializeField] private float timer = 0f;
    
    private PickItemUp pickItemUp;

    [SerializeField] private float attackDelay = 0.1f; //delay time for the attack, can be adjusted in the inspector
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //hammerRangeCollider = hammerRange.GetComponent<Collider>();
        pickItemUp = player.GetComponent<PickItemUp>();
    }

    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0 && hammer != null && crowBar != null)
        {
            hammer.SetActive(false);
            crowBar.SetActive(false);
        }
    }
    public void attack()
    {
        Debug.Log(gameObject.name + " is attacking | Hammer: " +hammer.name + " | ID: " + hammer.GetInstanceID(),hammer);
        //hammerRangeCollider.enabled = true;

        if (pickItemUp.isCrowbar)
        {
            crowBar.SetActive(true);
        }
        else if (pickItemUp.isHammer)
        {
            hammer.SetActive(true);
        }
            timer = attackDelay;
    }
}
