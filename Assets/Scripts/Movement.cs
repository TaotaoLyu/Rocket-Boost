using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    [SerializeField] InputAction thrust;
    [SerializeField] InputAction rotate;
    [SerializeField] float thrustStrength = 100f;
    [SerializeField] float rotateStrength = 10f;
    [SerializeField] AudioClip mainEngineAudio;

    [SerializeField] ParticleSystem mainBoosterParticle;
    [SerializeField] ParticleSystem leftBoosterParticle;
    [SerializeField] ParticleSystem rightBoosterParticle;
    Rigidbody rigidbody;
    AudioSource audioSource;

    void Start()
    {
        rigidbody = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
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
            if (!audioSource.isPlaying)
                // audioSource.Play();
                audioSource.PlayOneShot(mainEngineAudio);
            if (!mainBoosterParticle.isPlaying)
                mainBoosterParticle.Play();
        }
        else
        {
            if (audioSource.isPlaying)
                audioSource.Stop();
            if (mainBoosterParticle.isPlaying)
                mainBoosterParticle.Stop();
        }
    }

    void ProcessRotate()
    {
        float rotationInput = rotate.ReadValue<float>();

        if (rotationInput == 0f)
        {
            if (leftBoosterParticle.isPlaying)
                leftBoosterParticle.Stop();
            if (rightBoosterParticle.isPlaying)
                rightBoosterParticle.Stop();
            return;
        }
        else if (rotationInput < 0)
        {
            if (leftBoosterParticle.isPlaying)
                leftBoosterParticle.Stop();
            if (!rightBoosterParticle.isPlaying)
                rightBoosterParticle.Play();
        }
        else if (rotationInput > 0)
        {
            if (rightBoosterParticle.isPlaying)
                rightBoosterParticle.Stop();
            if (!leftBoosterParticle.isPlaying)
                leftBoosterParticle.Play();
        }

        float angle = -rotationInput * rotateStrength * Time.fixedDeltaTime;
        Quaternion deltaRotation = Quaternion.Euler(0, 0, angle);

        rigidbody.MoveRotation(rigidbody.rotation * deltaRotation);
        // Debug.Log($"rotation {rotationInput}");
        // if(rotationInput<0)
        // {
        //     transform.Rotate(Vector3.forward*100);
        // }
        // else if(rotationInput>0)
        // {
        //     transform.Rotate(-Vector3.forward);
        // }

    }

    void OnDisable()
    {
        if (leftBoosterParticle.isPlaying)
            leftBoosterParticle.Stop();
        if (rightBoosterParticle.isPlaying)
            rightBoosterParticle.Stop();
        if (mainBoosterParticle.isPlaying)
            mainBoosterParticle.Stop();
    }
}
