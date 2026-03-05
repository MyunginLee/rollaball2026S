using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerMove : MonoBehaviour
{
    Rigidbody rb;
    Vector2 movementVector;
    Vector3 actualVector;
    float movementX, movementY;
    public float speed;
    public GameObject pickup_Parent;
    private GameObject[] pickup;
    private int Score;
    public TextMeshProUGUI countText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pickup = new GameObject[1000];
        speed = 3f;
        rb = GetComponent<Rigidbody>();
        for(int i = 0; i < 1000; i++)
        {
            pickup[i] = GameObject.Instantiate(pickup_Parent);
            pickup[i].transform.position = new Vector3( Random.Range(-4f, 4f), 1f, i);
        }
    }
    void OnMove(InputValue movementValue)
    {
        movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        actualVector = new Vector3(movementX, 0f, movementY);
        rb.AddForce(actualVector * speed);
    }

    // if collision happens + if it collided with tag: collectibles -> disappears
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Collectibles"))
        {
            other.gameObject.SetActive(false);
            Score++;
            countText.text = "Score: " + Score.ToString();
            Debug.Log(Score);
        }
        else
        {
            Debug.Log("wrong");
            rb.AddForce(new Vector3(0f, 20000f, 0f));
        }
    }



}
