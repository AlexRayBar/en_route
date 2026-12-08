using UnityEngine;

/// Put this on the van. The van follows RoadPath; the player only switches lanes.
[RequireComponent(typeof(Rigidbody))]
public class VanController : MonoBehaviour
{
    /// Fired when the van moves to a new lane (passes the new lane index).
    public static event System.Action<int> LaneChanged;

    public float laneSwitchSpeed = 14f; // higher = snappier

    [Header("Steering look")]
    public float turnAngle = 18f;         // degrees the van turns left/right (Y axis) while changing lane
    public float leanAngle = 6f;          // degrees of body roll (Z axis). Make it negative to lean the other way.
    public float rotationSmoothing = 10f; // higher = snappier turn, lower = softer

    int lane;       // 0 = leftmost lane
    float lateral;  // current sideways offset from the road path line, in metres
    float steer;    // smoothed -1..1 steering amount

    void Awake()
    {
        var rb = GetComponent<Rigidbody>();
        rb.isKinematic = true; // moved by hand; needed so trigger events fire
        rb.useGravity = false;
    }

    void Start()
    {
        var path = RoadPath.Instance;
        lane = path.StartLane;
        lateral = path.LaneOffset(lane);
    }

    void Update()
    {
        var gm = GameManager.Instance;
        var path = RoadPath.Instance;
        if (!gm.IsPlaying || path == null || Time.deltaTime <= 0f) return;

        int change = LaneInput.ReadLaneChange();
        if (change != 0)
        {
            int newLane = Mathf.Clamp(lane + change, 0, path.laneCount - 1);
            if (newLane != lane) { lane = newLane; LaneChanged?.Invoke(lane); }
        }

        float target = path.LaneOffset(lane);
        float newLateral = Mathf.Lerp(lateral, target, 1f - Mathf.Exp(-laneSwitchSpeed * Time.deltaTime));
        float sideVelocity = (newLateral - lateral) / Time.deltaTime;
        lateral = newLateral;

        // How hard the van is steering, from -1 (left) to 1 (right), smoothed so it eases in and out.
        float reference = Mathf.Max(0.01f, path.laneWidth * laneSwitchSpeed * 0.35f);
        float steerTarget = Mathf.Clamp(sideVelocity / reference, -1f, 1f);
        steer = Mathf.Lerp(steer, steerTarget, 1f - Mathf.Exp(-rotationSmoothing * Time.deltaTime));

        path.Evaluate(gm.Distance, out Vector3 p, out Vector3 fwd);
        transform.position = p + path.Right(fwd) * lateral;

        // Turn on Y (points the nose toward the new lane) plus a small roll on Z.
        transform.rotation = Quaternion.LookRotation(fwd, Vector3.up)
                           * Quaternion.Euler(0f, steer * turnAngle, -steer * leanAngle);
    }

    void OnTriggerEnter(Collider other)
    {
        var obj = other.GetComponentInParent<WorldObject>();
        if (obj == null) return;

        if (obj.kind == WorldObject.Kind.Obstacle)
        {
            GameManager.Instance.Crash();
        }
        else if (obj.kind == WorldObject.Kind.Parcel)
        {
            GameManager.Instance.AddParcel();
            Destroy(obj.gameObject);
        }
    }
}