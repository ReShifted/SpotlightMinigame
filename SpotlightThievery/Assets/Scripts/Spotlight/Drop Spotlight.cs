using UnityEngine;

public class DropSpotlight : MonoBehaviour
{
    [SerializeField] private GameObject DroppedSpotlight;
    [SerializeField] private Vector3 DropPosition;
    [SerializeField] private float DropDistance;
    private Spotlight spotlight;
    public bool hasDropped;
    public float DropTime = 2;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spotlight = GetComponent<Spotlight>();
    }

    // Update is called once per frame
    void Update()
    {
        DropPosition = transform.position + new Vector3(0, DropDistance, 0);
    }

    public void DropingSpotlight()
    {
        if (hasDropped || spotlight.players.Count < 2)
        {
            return;
        }

        if (spotlight.countDownToReshuffleCurrent <= DropTime && spotlight.players.Count >= 2)
        {
            Instantiate(DroppedSpotlight, DropPosition, Quaternion.identity);
            hasDropped = true;
        }
    }
}
