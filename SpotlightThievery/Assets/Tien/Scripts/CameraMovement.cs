using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private GameObject player_1;
    [SerializeField] private GameObject player_2;
    [SerializeField] private GameObject player_3;
    [SerializeField] private GameObject player_4;

    private Vector3 targetPosition;

   

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        targetPosition = (player_1.transform.position + player_2.transform.position + player_3.transform.position + player_4.transform.position) / 4f;
        gameObject.transform.position = Vector3.Lerp(gameObject.transform.position, targetPosition, Time.deltaTime);
    }
}
