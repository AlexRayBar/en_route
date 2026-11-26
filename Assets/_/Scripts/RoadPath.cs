using System.Collections.Generic;
using UnityEngine;

/// The line the van follows through YOUR map. Put this on an empty object and make empty child
/// objects along the middle of your road (in order). The game builds a smooth curve through them.
/// The lanes are spread evenly either side of this line, laneWidth apart.
public class RoadPath : MonoBehaviour
{
    public static RoadPath Instance { get; private set; }

    [Range(2, 5)] public int laneCount = 3; // how many lanes the van can switch between
    public float laneWidth = 2.5f;      // distance between lane centres (the road needs ~laneCount x this width)
    [Tooltip("0 = leftmost lane. -1 = the middle lane (the right-hand one when the count is even).")]
    public int startLane = -1;
    public bool closedLoop = false;     // tick if the last point connects back to the first
    [Range(4, 40)] public int samplesPerSegment = 16;

    readonly List<Vector3> pos = new List<Vector3>();
    readonly List<float> cum = new List<float>();
    public float Length { get; private set; }

    void Awake() { Instance = this; Build(); }

    void Build()
    {
        pos.Clear(); cum.Clear(); Length = 0f;

        var pts = new List<Vector3>();
        foreach (Transform c in transform) pts.Add(c.position);
        int n = pts.Count;
        if (n < 2) return;

        int segs = closedLoop ? n : n - 1;
        for (int i = 0; i < segs; i++)
        {
            Vector3 p0 = pts[Idx(i - 1, n)], p1 = pts[Idx(i, n)], p2 = pts[Idx(i + 1, n)], p3 = pts[Idx(i + 2, n)];
            for (int s = 0; s < samplesPerSegment; s++)
                pos.Add(CatmullRom(p0, p1, p2, p3, s / (float)samplesPerSegment));
        }
        pos.Add(closedLoop ? pts[0] : pts[n - 1]);

        cum.Add(0f);
        for (int i = 1; i < pos.Count; i++)
        {
            Length += Vector3.Distance(pos[i - 1], pos[i]);
            cum.Add(Length);
        }
    }

    int Idx(int i, int n) => closedLoop ? ((i % n) + n) % n : Mathf.Clamp(i, 0, n - 1);

    static Vector3 CatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        float t2 = t * t, t3 = t2 * t;
        return 0.5f * ((2f * p1) + (-p0 + p2) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 + (-p0 + 3f * p1 - 3f * p2 + p3) * t3);
    }

    Vector3 PosAt(float d)
    {
        d = closedLoop ? Mathf.Repeat(d, Length) : Mathf.Clamp(d, 0f, Length);
        int lo = 0, hi = cum.Count - 1;
        while (hi - lo > 1)
        {
            int mid = (lo + hi) / 2;
            if (cum[mid] <= d) lo = mid; else hi = mid;
        }
        float seg = cum[hi] - cum[lo];
        float t = seg > 1e-5f ? (d - cum[lo]) / seg : 0f;
        return Vector3.Lerp(pos[lo], pos[hi], t);
    }

    /// Position and forward direction at a distance along the road (distance can keep growing on a loop).
    public void Evaluate(float distance, out Vector3 position, out Vector3 forward)
    {
        position = PosAt(distance);
        Vector3 f = PosAt(distance + 1f) - PosAt(distance - 1f);
        forward = f.sqrMagnitude > 1e-6f ? f.normalized : Vector3.forward;
    }

    public Vector3 Right(Vector3 forward) => Vector3.Cross(Vector3.up, forward).normalized;

    public int StartLane => startLane >= 0 ? Mathf.Min(startLane, laneCount - 1) : laneCount / 2;

    /// Sideways offset from the path line for a lane index (0 = leftmost).
    public float LaneOffset(int lane) => (lane - (laneCount - 1) * 0.5f) * laneWidth;

    // Draws the three lanes in the Scene view so you can check they sit on your road.
    void OnDrawGizmos()
    {
        if (!Application.isPlaying) Build();
        if (pos.Count < 2) return;

        foreach (Transform c in transform) { Gizmos.color = Color.white; Gizmos.DrawSphere(c.position, 0.4f); }

        for (int i = 0; i < pos.Count - 1; i++)
        {
            Vector3 f = (pos[i + 1] - pos[i]).normalized;
            Vector3 r = Right(f);
            Gizmos.color = Color.white; // the path line itself
            Gizmos.DrawLine(pos[i], pos[i + 1]);
            for (int l = 0; l < laneCount; l++)
            {
                Gizmos.color = l == StartLane ? Color.yellow : Color.cyan;
                Gizmos.DrawLine(pos[i] + r * LaneOffset(l), pos[i + 1] + r * LaneOffset(l));
            }
        }
    }
}
