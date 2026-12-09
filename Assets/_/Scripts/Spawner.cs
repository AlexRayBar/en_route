using UnityEngine;

/// Places rows of obstacles along your road path. Every row leaves one lane open.
/// By default the WHOLE road is filled before the run starts, so nothing pops into view.
/// Rows that contain moving cars get extra room around them, so the open lane stays open.
public class Spawner : MonoBehaviour
{
    public GameObject[] obstaclePrefabs;

    [Header("Whole-road placement (default)")]
    [Tooltip("Fill the whole road with obstacles before the run starts. Closed loops always use the streaming mode below.")]
    public bool placeWholeRoadAtStart = true;
    [Tooltip("Metres from the start of the road to the first row.")]
    public float firstRowDistance = 40f;
    [Tooltip("Metres between rows near the start (easier).")]
    public float startSpacing = 22f;
    [Tooltip("Metres between rows near the end of the road (harder).")]
    public float endSpacing = 14f;
    [Tooltip("Metres kept clear before the end of the road.")]
    public float endMargin = 15f;

    [Header("Moving cars")]
    [Tooltip("A moving car stays parked until the van is this close (metres). Smaller = it drifts less, so rows stay fair.")]
    public float movingActivateDistance = 35f;
    [Tooltip("Extra metres of safety added around rows with moving cars.")]
    public float movingExtraMargin = 6f;

    [Header("Streaming mode (only if whole-road placement is off, or on a closed loop)")]
    public float spawnAhead = 80f;       // metres ahead of the van
    public float startInterval = 1.2f;   // seconds between rows at the start
    public float minInterval = 0.7f;     // seconds between rows at top speed

    [Range(0f, 1f)] public float doubleBlockChance = 0.5f; // only matters with 3+ lanes

    const float MaxDrift = 45f;

    class Row
    {
        public System.Collections.Generic.List<int> lanes = new System.Collections.Generic.List<int>();
        public System.Collections.Generic.List<GameObject> prefabs = new System.Collections.Generic.List<GameObject>();
        public float driftAhead; // how far a slow car may creep toward the NEXT row
        public float driftBack;  // how far an oncoming car may come toward the PREVIOUS row
    }

    float timer;
    bool warned;
    bool preplaced;

    void Start()
    {
        var path = RoadPath.Instance;
        if (!placeWholeRoadAtStart || path == null || path.closedLoop) return;

        preplaced = true;
        float end = path.Length - endMargin;
        float d = firstRowDistance;

        while (true)
        {
            var row = PlanRow(path);
            if (row == null) break;

            d += row.driftBack;               // room for an oncoming car to travel toward the previous row
            if (d >= end) break;

            PlaceRow(row, d, path, true);

            float t = Mathf.Clamp01(d / Mathf.Max(1f, path.Length));
            d += Mathf.Max(4f, Mathf.Lerp(startSpacing, endSpacing, t)) + row.driftAhead; // room for a slow car to creep ahead
        }
    }

    void Update()
    {
        if (preplaced) return;

        var gm = GameManager.Instance;
        var path = RoadPath.Instance;
        if (!gm.IsPlaying || path == null) return;

        timer -= Time.deltaTime;
        if (timer > 0f) return;

        float d = gm.Distance + spawnAhead;
        if (path.closedLoop || d < path.Length - 10f)
        {
            var row = PlanRow(path);
            if (row != null) PlaceRow(row, d, path, false);
        }

        float t = Mathf.InverseLerp(gm.startSpeed, gm.maxSpeed, gm.Speed);
        timer = Mathf.Lerp(startInterval, minInterval, t);
    }

    // Decides what a row contains (lanes, prefabs) and how much room moving cars will need.
    Row PlanRow(RoadPath path)
    {
        var valid = new System.Collections.Generic.List<GameObject>();
        if (obstaclePrefabs != null) foreach (var o in obstaclePrefabs) if (o != null) valid.Add(o);
        if (valid.Count == 0)
        {
            if (!warned)
            {
                Debug.LogWarning("Spawner: Obstacle Prefabs is empty or has empty slots. Drag your obstacle prefabs from the Project window into the list.", this);
                warned = true;
            }
            return null;
        }

        var row = new Row();
        int count = path.laneCount;
        int free = Random.Range(0, count);
        var blocked = new System.Collections.Generic.List<int>();
        for (int l = 0; l < count; l++) if (l != free) blocked.Add(l);

        // Sometimes leave an extra lane open so rows are not always packed.
        if (blocked.Count > 1 && Random.value > doubleBlockChance) blocked.RemoveAt(Random.Range(0, blocked.Count));

        float vanSpeed = GameManager.Instance != null ? GameManager.Instance.startSpeed : 12f;

        foreach (int l in blocked)
        {
            var prefab = valid[Random.Range(0, valid.Count)];
            row.lanes.Add(l);
            row.prefabs.Add(prefab);

            var w = prefab.GetComponent<WorldObject>();
            if (w != null && w.moveSpeed != 0f)
            {
                // How far will this car travel before the van reaches it? (Uses the slowest van speed = worst case.)
                float v = Mathf.Abs(w.moveSpeed) + w.speedVariance;
                if (w.moveSpeed > 0f)
                {
                    float closing = Mathf.Max(2f, vanSpeed - v);
                    row.driftAhead = Mathf.Max(row.driftAhead, Mathf.Min(MaxDrift, v * movingActivateDistance / closing + movingExtraMargin));
                }
                else
                {
                    float closing = vanSpeed + v;
                    row.driftBack = Mathf.Max(row.driftBack, Mathf.Min(MaxDrift, v * movingActivateDistance / closing + movingExtraMargin));
                }
            }
        }
        return row;
    }

    void PlaceRow(Row row, float d, RoadPath path, bool prePlaced)
    {
        path.Evaluate(d, out Vector3 p, out Vector3 fwd);
        Vector3 right = path.Right(fwd);
        Quaternion rot = Quaternion.LookRotation(fwd, Vector3.up);

        for (int i = 0; i < row.lanes.Count; i++)
        {
            float lateral = path.LaneOffset(row.lanes[i]);
            var go = Instantiate(row.prefabs[i], p + right * lateral, rot);
            Tag(go, d, lateral, 0f, prePlaced);
        }
    }

    void Tag(GameObject go, float d, float lateral, float height, bool prePlaced)
    {
        var w = go.GetComponent<WorldObject>();
        if (w == null) return;

        w.Place(d, lateral, height);
        if (prePlaced)
        {
            w.despawnAhead = float.PositiveInfinity;   // far-away obstacles must not be deleted
            w.activateWithin = movingActivateDistance; // moving ones start moving when the van is this close
        }
    }
}