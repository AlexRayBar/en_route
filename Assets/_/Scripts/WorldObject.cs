
using UnityEngine;

/// Put this on every obstacle (and parcel) prefab.
public class WorldObject : MonoBehaviour
{
    public enum Kind { Obstacle, Parcel, Scenery }
    public Kind kind = Kind.Obstacle;

    [Header("Movement (obstacles)")]
    public float moveSpeed = 0f;
    public float speedVariance = 0f;

    [Header("Activation")]
    public float activateWithin = 35f;

    [Header("Cleanup")]
    public float despawnBehind = 20f;
    public float despawnAhead = 250f;

    public static readonly System.Collections.Generic.List<WorldObject> Active =
        new System.Collections.Generic.List<WorldObject>();

    void OnEnable() { Active.Add(this); }
    void OnDisable() { Active.Remove(this); }

    public bool IsPlaced => placed;
    [HideInInspector] public bool passedCounted;

    [HideInInspector] public float pathDistance;
    [HideInInspector] public float lateralOffset;
    [HideInInspector] public float heightOffset;

    bool placed;
    bool movementActivated;

    void Awake()
    {
        if (moveSpeed != 0f)
        {
            float v = Mathf.Abs(moveSpeed) +
                      Random.Range(-speedVariance, speedVariance);

            moveSpeed = Mathf.Sign(moveSpeed) * Mathf.Max(0.5f, v);

            var rb = GetComponent<Rigidbody>();
            if (rb == null) rb = gameObject.AddComponent<Rigidbody>();

            rb.isKinematic = true;
            rb.useGravity = false;
        }
    }

    public void Place(float distanceAlongPath, float lateral, float height)
    {
        pathDistance = distanceAlongPath;
        lateralOffset = lateral;
        heightOffset = height;
        placed = true;
    }

    void Update()
    {
        if (kind == Kind.Parcel)
            transform.Rotate(0f, 120f * Time.deltaTime, 0f, Space.World);

        if (!placed) return;

        var gm = GameManager.Instance;
        var path = RoadPath.Instance;

        if (gm == null || path == null) return;

        if (moveSpeed != 0f && gm.IsPlaying)
        {
            // Wait until the van approaches.
            if (!movementActivated)
            {
                if (Mathf.Abs(pathDistance - gm.Distance) <= activateWithin)
                    movementActivated = true;
            }

            if (movementActivated)
            {
                pathDistance += moveSpeed * Time.deltaTime;

                path.Evaluate(pathDistance, out Vector3 p, out Vector3 fwd);

                transform.position =
                    p + path.Right(fwd) * lateralOffset +
                    Vector3.up * heightOffset;

                transform.rotation = Quaternion.LookRotation(
                    moveSpeed < 0f ? -fwd : fwd,
                    Vector3.up
                );
            }
        }

        if (gm.Distance - pathDistance > despawnBehind ||
            pathDistance - gm.Distance > despawnAhead)
        {
            Destroy(gameObject);
        }
    }
}
