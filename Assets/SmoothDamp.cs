using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class SmoothDamp : MonoBehaviour
{
    public Transform pointC;
    public Transform pointD;
    private float timer = 3f;
    Vector3 currentvelocity = new Vector3(5,0,0);
    public float Speed = 0.3f;


    void Start()
    {

    }

    void Update()
    {
        transform.position = Vector3.SmoothDamp(transform.position, pointD.position,ref currentvelocity, timer);
        if ( Vector3.Distance(transform.position, pointD.position) <= 0.1f)
        {
            //Debug.Log("got there");
            transform.position = pointC.position;
            //timer = 0f;
            currentvelocity = new Vector3(5, 0, 0);
        }
        timer += Time.deltaTime * Speed;
        //if (ismoving)
        //{
        //    timer += Time.deltaTime;
        //    transform.position = Vector3.Lerp(startpos, startpos + Vector3.right * 5, timer / duration);

        //    if (timer >= duration)
        //    {
        //        transform.position = startpos.position;
        //        ismoving = false;
        //    }

        //}
    }
}
