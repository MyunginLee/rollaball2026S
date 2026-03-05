using UnityEngine;

public class CameraMove : MonoBehaviour
{
    public GameObject Player, Camera;
    Vector3 Distance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Distance = Camera.transform.position - Player.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        Camera.transform.position = Player.transform.position + Distance;
    }
}
