using UnityEngine;

public class FootstepController : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip[] walkClips;
    public AudioClip[] runClips; // Optional: leave empty to reuse walkClips

    [Header("Timing & Speed")]
    public float walkStepInterval = 0.5f;
    public float runStepInterval = 0.3f;
    public float runSpeedThreshold = 6.0f; // Speed above this triggers running

    private CharacterController controller;
    private float stepTimer;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        float currentSpeed = controller.velocity.magnitude;

        if (controller.isGrounded && currentSpeed > 0.2f)
        {
            stepTimer -= Time.deltaTime;
            if (stepTimer <= 0f)
            {
                bool isRunning = currentSpeed >= runSpeedThreshold;
                PlayFootstep(isRunning);

                // Reset timer using the faster interval when running
                stepTimer = isRunning ? runStepInterval : walkStepInterval;
            }
        }
        else
        {
            stepTimer = 0f;
        }
    }

    void PlayFootstep(bool isRunning)
    {
        // Use runClips if assigned; otherwise fall back to walkClips
        AudioClip[] activeClips = (isRunning && runClips.Length > 0) ? runClips : walkClips;
        if (activeClips.Length == 0) return;

        // Running steps sound slightly louder and sharper
        audioSource.pitch = isRunning ? Random.Range(1.05f, 1.2f) : Random.Range(0.9f, 1.05f);
        audioSource.volume = isRunning ? Random.Range(0.9f, 1.0f) : Random.Range(0.6f, 0.8f);

        AudioClip clip = activeClips[Random.Range(0, activeClips.Length)];
        audioSource.PlayOneShot(clip);
    }
}
