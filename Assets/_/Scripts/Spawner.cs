using UnityEngine;

/// Places rows of obstacles ahead of the van ALONG your road path. Every row leaves one lane open.
public class Spawner : MonoBehaviour
{
    public GameObject[] obstaclePrefabs;
    public GameObject parcelPrefab;

    public float spawnAhead = 80f;       // metres ahead of the van
    public float startInterval = 1.2f;   // seconds between rows at the start
    public float minInterval = 0.7f;     // seconds between rows at top speed
    [Range(0f, 1f)] public float doubleBlockChance = 0.5f; // only matters with 3+ lanes
    [Range(0f, 1f)] public float parcelChance = 0.7f;

    float timer;
    bool warned;

    void Update()
    {
        var gm = GameManager.Instance;
        var path = RoadPath.Instance;
        if (!gm.IsPlaying || path == null) return;

        timer -= Time.deltaTime;
        if (timer > 0f) return;

        float d = gm.Distance + spawnAhead;
        if (path.closedLoop || d < path.Length - 10f) SpawnRow(d, path);

        float t = Mathf.InverseLerp(gm.startSpeed, gm.maxSpeed, gm.Speed);
        timer = Mathf.Lerp(startInterval, minInterval, t);
    }

    void SpawnRow(float d, RoadPath path)
    {
        // Ignore empty slots so one missing prefab can't stop the whole spawner.
        var valid = new System.Collections.Generic.List<GameObject>();
        if (obstaclePrefabs != null) foreach (var o in obstaclePrefabs) if (o != null) valid.Add(o);
        if (valid.Count == 0)
        {
            if (!warned)
            {
                Debug.LogWarning("Spawner: Obstacle Prefabs is empty or has empty slots. Drag your obstacle prefabs from the Project window into the list.", this);
                warned = true;
            }
            return;
        }

        path.Evaluate(d, out Vector3 p, out Vector3 fwd);
        Vector3 right = path.Right(fwd);
        Quaternion rot = Quaternion.LookRotation(fwd, Vector3.up);

        int count = path.laneCount;
        int free = Random.Range(0, count);
        var blocked = new System.Collections.Generic.List<int>();
        for (int l = 0; l < count; l++) if (l != free) blocked.Add(l);

        // Sometimes leave an extra lane open so rows are not always packed.
        if (blocked.Count > 1 && Random.value > doubleBlockChance) blocked.RemoveAt(Random.Range(0, blocked.Count));

        foreach (int l in blocked)
        {
            var prefab = valid[Random.Range(0, valid.Count)];
            var go = Instantiate(prefab, p + right * path.LaneOffset(l), rot);
            Tag(go, d, path.LaneOffset(l), 0f);
        }

        if (parcelPrefab != null && Random.value < parcelChance)
        {
            var go = Instantiate(parcelPrefab, p + right * path.LaneOffset(free) + Vector3.up * 0.8f, rot);
            Tag(go, d, path.LaneOffset(free), 0.8f);
        }
    }

    static void Tag(GameObject go, float d, float lateral, float height)
    {
        var w = go.GetComponent<WorldObject>();
        if (w != null) w.Place(d, lateral, height);
    }
}