using UnityEngine;

public class DropSpotlight : MonoBehaviour
{
    [SerializeField] private GameObject DroppedSpotlight;
    [SerializeField] private Vector3 DropPosition;
    private Spotlight spotlight;
    public bool hasDropped;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spotlight = GetComponent<Spotlight>();
    }

    // Update is called once per frame
    void Update()
    {
        DropPosition = transform.position;
    }

    public void DropingSpotlight()
    {
        if (hasDropped || spotlight.players.Count < 2)
        {
            return;
        }

        if (spotlight.countDownToReshuffleCurrent <= 1)
        {
            Instantiate(DroppedSpotlight, DropPosition, Quaternion.identity);
            hasDropped = true;
        }
    }
}
