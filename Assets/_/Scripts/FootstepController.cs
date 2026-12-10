
using UnityEngine;

public class FootstepController : MonoBehaviour
{
    public AudioSource audioSource;

    [Header("Footstep Sounds")]
    public AudioClip[] walkClips;
    public AudioClip[] runClips;

    [Header("Jump Sounds")]
    public AudioClip[] jumpClips;

    [Header("Timing & Speed")]
    public float walkStepInterval = 0.5f;
    public float runStepInterval = 0.3f;
    public float runSpeedThreshold = 6.0f;

    [Header("Jump Settings")]
    public float jumpVolume = 1f;
    public Vector2 jumpPitch = new Vector2(0.95f, 1.05f);

    private CharacterController controller;
    private float stepTimer;
    private bool wasGrounded;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        wasGrounded = controller.isGrounded;
    }

    void Update()
    {
        bool isGrounded = controller.isGrounded;
        float currentSpeed = controller.velocity.magnitude;

        // Detect jump
        if (wasGrounded && !isGrounded && controller.velocity.y > 0.1f)
        {
            PlayJump();
        }

        wasGrounded = isGrounded;

        // Walking and running
        if (isGrounded && currentSpeed > 0.2f)
        {
            stepTimer -= Time.deltaTime;

            if (stepTimer <= 0f)
            {
                bool isRunning = currentSpeed >= runSpeedThreshold;
                PlayFootstep(isRunning);

                stepTimer = isRunning ? runStepInterval : walkStepInterval;
            }
        }
        else
        {
            stepTimer = 0f;
        }
    }

    void PlayJump()
    {
        if (jumpClips == null || jumpClips.Length == 0) return;

        AudioClip clip = jumpClips[Random.Range(0, jumpClips.Length)];

        audioSource.pitch = Random.Range(jumpPitch.x, jumpPitch.y);
        audioSource.volume = jumpVolume;

        audioSource.PlayOneShot(clip);
    }

    void PlayFootstep(bool isRunning)
    {
        AudioClip[] activeClips =
            (isRunning && runClips.Length > 0) ? runClips : walkClips;

        if (activeClips.Length == 0) return;

        audioSource.pitch = isRunning
            ? Random.Range(1.05f, 1.2f)
            : Random.Range(0.9f, 1.05f);

        audioSource.volume = isRunning
            ? Random.Range(0.9f, 1.0f)
            : Random.Range(0.6f, 0.8f);

        AudioClip clip = activeClips[Random.Range(0, activeClips.Length)];
        audioSource.PlayOneShot(clip);
    }
}
