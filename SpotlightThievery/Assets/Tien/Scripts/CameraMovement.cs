using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private GameObject player_1;
    [SerializeField] private GameObject player_2;
    [SerializeField] private GameObject player_3;
    [SerializeField] private GameObject player_4;

    private Vector3 targetPosition;
    private Vector3 targetCameraView;

    [SerializeField] private GameObject camera;

    [SerializeField] private float cameraPositionX = 0;
    [SerializeField] private float cameraPositionY = 0;
    [SerializeField] private float cameraPositionZ = 0;


    private Vector3 cameraRotation;
    private float cameraCurrentRotationX;
    private float cameraCurrentRotationY;
    private float cameraCurrentRotationZ;

    [SerializeField] private float cameraRotationX = 0;
    [SerializeField] private float cameraRotationY = 0;
    [SerializeField] private float cameraRotationZ = 0;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cameraCurrentRotationX = camera.transform.rotation.x;
        cameraCurrentRotationY = camera.transform.rotation.y;
        cameraCurrentRotationZ = camera.transform.rotation.z;
       
    }

    // Update is called once per frame
    void Update()
    {
        targetPosition = (player_1.transform.position + player_2.transform.position + player_3.transform.position + player_4.transform.position) / 4f;
        targetCameraView = new Vector3(targetPosition.x + cameraPositionX ,gameObject.transform.position.y, targetPosition.z + cameraPositionZ);
        gameObject.transform.position = Vector3.Lerp(gameObject.transform.position, targetCameraView, Time.deltaTime * 3);

        camera.transform.rotation = Quaternion.Euler(cameraCurrentRotationX + cameraRotationX, cameraCurrentRotationY + cameraRotationY, cameraCurrentRotationZ + cameraRotationZ);
    }
}
