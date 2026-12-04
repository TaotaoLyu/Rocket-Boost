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
            StartThrusting();
        }
        else
        {
            StopThrusting();
        }
    }
    void StartThrusting()
    {
        // rigidbody.AddRelativeForce(0,1,0);
        rigidbody.AddRelativeForce(Vector3.up * thrustStrength * Time.fixedDeltaTime);
        if (!audioSource.isPlaying)
            // audioSource.Play();
            audioSource.PlayOneShot(mainEngineAudio);
        if (!mainBoosterParticle.isPlaying)
            mainBoosterParticle.Play();
    }
    void StopThrusting()
    {
        if (audioSource.isPlaying)
            audioSource.Stop();
        if (mainBoosterParticle.isPlaying)
            mainBoosterParticle.Stop();
    }



    void ProcessRotate()
    {
        float rotationInput = rotate.ReadValue<float>();

        if (rotationInput == 0f)
        {
            StopRotating();
            return;
        }
        else if (rotationInput < 0)
        {
            RotateRight();
        }
        else if (rotationInput > 0)
        {
            RotateLeft();
        }

        ApplyRotation(rotationInput);

    }



    void StopRotating()
    {
        if (leftBoosterParticle.isPlaying)
            leftBoosterParticle.Stop();
        if (rightBoosterParticle.isPlaying)
            rightBoosterParticle.Stop();
    }

    void RotateRight()
    {
        if (leftBoosterParticle.isPlaying)
            leftBoosterParticle.Stop();
        if (!rightBoosterParticle.isPlaying)
            rightBoosterParticle.Play();
    }
    void RotateLeft()
    {
        if (rightBoosterParticle.isPlaying)
            rightBoosterParticle.Stop();
        if (!leftBoosterParticle.isPlaying)
            leftBoosterParticle.Play();
    }
    void ApplyRotation(float rotationInput)
    {
        float angle = -rotationInput * rotateStrength * Time.fixedDeltaTime;
        Quaternion deltaRotation = Quaternion.Euler(0, 0, angle);

        rigidbody.MoveRotation(rigidbody.rotation * deltaRotation);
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
