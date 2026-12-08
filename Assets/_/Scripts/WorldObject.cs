using UnityEngine;

/// Put this on every obstacle (and parcel) prefab. Obstacles can stand still or drive along the road.
/// They need a Collider with "Is Trigger" ticked. The model's front must point along the prefab's blue arrow.
public class WorldObject : MonoBehaviour
{
    public enum Kind { Obstacle, Parcel, Scenery }
    public Kind kind = Kind.Obstacle;

    [Header("Movement (obstacles)")]
    [Tooltip("Metres per second along the road. 0 = parked. Positive = drives the same way as the van (use less than the van's speed, so you catch up). Negative = oncoming traffic.")]
    public float moveSpeed = 0f;
    [Tooltip("Random +/- metres per second added to the speed when it spawns, so cars differ.")]
    public float speedVariance = 0f;

    [Header("Cleanup")]
    public float despawnBehind = 20f;  // delete once the van is this far past it
    public float despawnAhead = 250f;  // delete if it pulls away this far ahead

    /// All live obstacles/parcels (used by ConditionWatcher).
    public static readonly System.Collections.Generic.List<WorldObject> Active = new System.Collections.Generic.List<WorldObject>();
    void OnEnable() { Active.Add(this); }
    void OnDisable() { Active.Remove(this); }
    public bool IsPlaced => placed;
    [HideInInspector] public bool passedCounted;

    // Set by Spawner.
    [HideInInspector] public float pathDistance;
    [HideInInspector] public float lateralOffset;
    [HideInInspector] public float heightOffset;
    bool placed;

    void Awake()
    {
        if (moveSpeed != 0f)
        {
            float v = Mathf.Abs(moveSpeed) + Random.Range(-speedVariance, speedVariance);
            moveSpeed = Mathf.Sign(moveSpeed) * Mathf.Max(0.5f, v);

            // A moving trigger works best with a kinematic Rigidbody.
            var rb = GetComponent<Rigidbody>();
            if (rb == null) rb = gameObject.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;
        }
    }

    /// Called by Spawner right after it creates this object.
    public void Place(float distanceAlongPath, float lateral, float height)
    {
        pathDistance = distanceAlongPath;
        lateralOffset = lateral;
        heightOffset = height;
        placed = true;
    }

    void Update()
    {
        if (kind == Kind.Parcel) transform.Rotate(0f, 120f * Time.deltaTime, 0f, Space.World);
        if (!placed) return;

        var gm = GameManager.Instance;
        var path = RoadPath.Instance;

        if (moveSpeed != 0f && gm.IsPlaying && path != null)
        {
            pathDistance += moveSpeed * Time.deltaTime;
            path.Evaluate(pathDistance, out Vector3 p, out Vector3 fwd);
            transform.position = p + path.Right(fwd) * lateralOffset + Vector3.up * heightOffset;
            transform.rotation = Quaternion.LookRotation(moveSpeed < 0f ? -fwd : fwd, Vector3.up);
        }

        if (gm.Distance - pathDistance > despawnBehind || pathDistance - gm.Distance > despawnAhead)
            Destroy(gameObject);
    }
}