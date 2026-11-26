using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// Put this on the van. Drives it from your driveway onto the start of the road path along a smooth,
/// rounded turn, then tells GameManager to start the 3-2-1 countdown. No Animator needed.
public class IntroSequence : MonoBehaviour
{
    [Tooltip("Empty object on the driveway. Its blue arrow must point the way the van leaves (rotate Y only).")]
    public Transform driveStart;

    [Tooltip("Metres the van drives straight out of the driveway before it starts turning.")]
    public float exitStraight = 2f;

    [Tooltip("Bigger = wider, gentler turn. Smaller = tighter turn. Try 0.4 to 0.9.")]
    [Range(0.2f, 1.2f)] public float turnRoundness = 0.6f;

    public float startDelay = 0.8f;
    public float driveSeconds = 4f;

    readonly List<Vector3> pts = new List<Vector3>();
    readonly List<float> cum = new List<float>();

    IEnumerator Start()
    {
        var path = RoadPath.Instance;
        path.Evaluate(0f, out Vector3 pathStart, out Vector3 f2);
        Vector3 end = pathStart + path.Right(f2) * path.LaneOffset(path.StartLane); // the starting lane

        Vector3 a = driveStart.position;
        Vector3 d0 = Flat(driveStart.forward, f2); // heading out of the driveway
        Vector3 d2 = Flat(f2, d0);                 // heading along the road

        // 1) straight out of the driveway, 2) one smooth curve onto the road.
        Vector3 b = a + d0 * exitStraight;
        float h = Vector3.Distance(new Vector3(b.x, 0f, b.z), new Vector3(end.x, 0f, end.z)) * turnRoundness;
        Vector3 c1 = b + d0 * h;
        Vector3 c2 = end - d2 * h;

        pts.Clear(); cum.Clear();
        pts.Add(a); pts.Add(b);
        const int N = 60;
        for (int i = 1; i <= N; i++)
        {
            float t = i / (float)N, u = 1f - t;
            pts.Add(u * u * u * b + 3f * u * u * t * c1 + 3f * u * t * t * c2 + t * t * t * end);
        }
        cum.Add(0f);
        for (int i = 1; i < pts.Count; i++) cum.Add(cum[i - 1] + Vector3.Distance(pts[i - 1], pts[i]));
        float length = cum[cum.Count - 1];

        transform.SetPositionAndRotation(a, Quaternion.LookRotation(d0, Vector3.up));
        yield return new WaitForSeconds(startDelay);

        float time = 0f;
        while (time < 1f)
        {
            time += Time.deltaTime / driveSeconds;
            float e = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(time)); // speeds up, then slows to a stop
            float s = length * e;

            Vector3 pos = PosAt(s);
            pos.y = Mathf.Lerp(a.y, end.y, e);

            // Heading follows the curve. Sideways turning only, so the van can't tip over a kerb,
            // then it eases into the road's real slope for the last part.
            Vector3 heading = Flat(PosAt(Mathf.Min(s + 1f, length)) - PosAt(Mathf.Max(s - 1f, 0f)), d0);
            Quaternion rot = Quaternion.LookRotation(heading, Vector3.up);
            float w = Mathf.InverseLerp(0.7f, 1f, e);
            if (w > 0f) rot = Quaternion.Slerp(rot, Quaternion.LookRotation(f2, Vector3.up), w);

            transform.SetPositionAndRotation(pos, rot);
            yield return null;
        }

        transform.SetPositionAndRotation(end, Quaternion.LookRotation(f2, Vector3.up));
        GameManager.Instance.BeginCountdown();
    }

    Vector3 PosAt(float s)
    {
        s = Mathf.Clamp(s, 0f, cum[cum.Count - 1]);
        int lo = 0, hi = cum.Count - 1;
        while (hi - lo > 1)
        {
            int mid = (lo + hi) / 2;
            if (cum[mid] <= s) lo = mid; else hi = mid;
        }
        float seg = cum[hi] - cum[lo];
        float t = seg > 1e-5f ? (s - cum[lo]) / seg : 0f;
        return Vector3.Lerp(pts[lo], pts[hi], t);
    }

    // Keeps only the sideways heading of a direction.
    static Vector3 Flat(Vector3 v, Vector3 fallback)
    {
        Vector3 f = new Vector3(v.x, 0f, v.z);
        if (f.sqrMagnitude < 1e-4f) f = new Vector3(fallback.x, 0f, fallback.z);
        return f.normalized;
    }
}