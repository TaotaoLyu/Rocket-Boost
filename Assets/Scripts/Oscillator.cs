using UnityEngine;

public class Oscillator : MonoBehaviour
{
    [SerializeField] Vector3 startPosition;
    [SerializeField] Vector3 endPosition;
    [SerializeField] float speed;
    Rigidbody rigidbody;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidbody=GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float t=Mathf.PingPong(Time.time*speed, 1f);
        Vector3 position=Vector3.Lerp(startPosition, endPosition, t);
        rigidbody.MovePosition(position);


    }
}
