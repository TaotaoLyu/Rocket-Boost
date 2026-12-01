using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    [SerializeField] InputAction thrust;
    [SerializeField] InputAction rotate;
    [SerializeField] float thrustStrength=100f;

    Rigidbody rigidbody;

    void Start() 
    {
        rigidbody=GetComponent<Rigidbody>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable() 
    {
        thrust.Enable();
        rotate.Enable();
    }

    void FixedUpdate()
    {
        ProcessThrust();
        ProcessRotate();
    }

    void ProcessThrust()
    {
        if (thrust.IsPressed())
        {
            // rigidbody.AddRelativeForce(0,1,0);
            rigidbody.AddRelativeForce(Vector3.up * thrustStrength * Time.fixedDeltaTime);
            // Debug.Log("Dang, I need some space");
        }
    }

    void ProcessRotate()
    {
        float rotationInput=rotate.ReadValue<float>();
        // Debug.Log($"rotation {rotationInput}");

    }
}
