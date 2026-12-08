using Unity.VisualScripting;
using UnityEngine;

public class WavesMovesBackAndForth : MonoBehaviour
{
    [SerializeField] private Transform Point1;
    [SerializeField] private Transform Point2;
    private float speed;
    private bool goingToOne = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        goingToOne = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (goingToOne)
        {
            transform.position = Vector3.MoveTowards(transform.position, Point1.position, speed * Time.deltaTime);

        }
        if (Vector3.Distance(transform.position, Point1.position) < 0.001f)
        {
            goingToOne=false;
        }
        if (goingToOne = false)
        {

        }
    }
}
