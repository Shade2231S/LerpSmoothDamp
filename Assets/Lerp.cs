using UnityEngine;
using UnityEngine.UIElements;

public class Lerp : MonoBehaviour
{

    public Transform pointA;
    public Transform pointB;
    public float speed = 3f;


    private float timer = 0f;

    void Start()
    {

    }
    void Update()
    {
        transform.position = Vector3.Lerp(pointA.position, pointB.position, timer);
        if (transform.position == pointB.position)
        {
            transform.position = pointA.position;
            timer = 0f;
        }
        timer += Time.deltaTime * speed;
    }

}
