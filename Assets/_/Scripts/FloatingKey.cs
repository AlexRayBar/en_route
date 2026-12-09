using UnityEngine;

/// Makes an object (like a key in a mailbox) float up and down while spinning around its X axis.
/// Put this on the key object. No Rigidbody or Animator needed.
public class FloatingKey : MonoBehaviour
{
    [Header("Floating")]
    [Tooltip("How far it moves up and down, in the parent's units. Keep it small so the key stays inside the mailbox.")]
    public float height = 0.05f;
    [Tooltip("Up-and-down cycles per second. 0.5 = one bob every 2 seconds.")]
    public float bobsPerSecond = 0.5f;
    [Tooltip("Direction of the bobbing, in the parent's space.")]
    public Vector3 bobDirection = Vector3.up;

    [Header("Spinning")]
    [Tooltip("Degrees per second. Negative spins the other way.")]
    public float spinSpeed = 90f;
    [Tooltip("The axis it spins around, in the key's own space. (1, 0, 0) is the X axis.")]
    public Vector3 spinAxis = Vector3.right;

    [Header("Options")]
    [Tooltip("Start the bob at a random point so several keys do not move in sync.")]
    public bool randomStartPhase = false;
    [Tooltip("Keep moving even when Time.timeScale is 0 (for example during a pause).")]
    public bool useUnscaledTime = false;

    Vector3 startLocalPosition;
    Quaternion startLocalRotation;
    float angle;
    float phase;
    float elapsed;

    void Start()
    {
        startLocalPosition = transform.localPosition;
        startLocalRotation = transform.localRotation;
        if (randomStartPhase) phase = Random.value * Mathf.PI * 2f;
    }

    void Update()
    {
        float dt = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
        elapsed += dt;
        angle += spinSpeed * dt;

        // Smooth up and down (sine wave), starting from where you placed the key.
        float offset = Mathf.Sin(elapsed * bobsPerSecond * Mathf.PI * 2f + phase) * height;
        transform.localPosition = startLocalPosition + bobDirection.normalized * offset;

        // Spin around the chosen axis, starting from the key's original rotation (no drift over time).
        transform.localRotation = startLocalRotation * Quaternion.AngleAxis(angle, spinAxis.normalized);
    }
}