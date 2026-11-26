using UnityEngine;

/// Put this on the Main Camera. Holds an opening shot during the intro, glides behind the van
/// during the countdown, then follows the van along the road.
public class CameraRig : MonoBehaviour
{
    public Transform van;
    [Tooltip("Optional empty object marking the opening shot. If empty, the camera's own starting pose is used.")]
    public Transform introView;

    public float distanceBehind = 8f;
    public float height = 4.5f;
    public float lookAhead = 6f;
    public float sideFollow = 0.5f;      // 0 = stay centred on the road, 1 = follow the van's lane exactly
    public float glideSharpness = 2f;    // used during the countdown
    public float followSharpness = 10f;  // used while playing

    void Awake()
    {
        if (introView != null) transform.SetPositionAndRotation(introView.position, introView.rotation);
    }

    void LateUpdate()
    {
        var gm = GameManager.Instance;
        var path = RoadPath.Instance;
        if (gm.State == GameState.Intro || path == null || van == null) return;

        path.Evaluate(gm.Distance, out Vector3 p, out Vector3 fwd);
        Vector3 right = path.Right(fwd);
        float lateral = Vector3.Dot(van.position - p, right) * sideFollow;

        Vector3 targetPos = p + right * lateral - fwd * distanceBehind + Vector3.up * height;
        Vector3 lookAt = p + right * lateral + fwd * lookAhead;
        Quaternion targetRot = Quaternion.LookRotation(lookAt - targetPos, Vector3.up);

        float sharp = gm.State == GameState.Countdown ? glideSharpness : followSharpness;
        float k = 1f - Mathf.Exp(-sharp * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, targetPos, k);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, k);
    }
}
