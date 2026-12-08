using UnityEngine;
using UnityEngine.Events;

/// Exposes the van game's key moments as Inspector events, so you can wire effects by hand:
/// drag an object into an event, then pick a method to call (the same way as an "Invoke Events" action).
/// Put this on an empty object called "VanEvents".
public class VanEvents : MonoBehaviour
{
    [Tooltip("The countdown ends and the run starts (GO!).")]
    public UnityEvent onGo;
    [Tooltip("The van hits an obstacle.")]
    public UnityEvent onCrash;
    [Tooltip("The van reaches the end of the road (non-looping roads).")]
    public UnityEvent onFinished;
    [Tooltip("The van switches lane.")]
    public UnityEvent onLaneChange;

    void OnEnable()
    {
        GameManager.StateChanged += OnState;
        VanController.LaneChanged += OnLane;
    }

    void OnDisable()
    {
        GameManager.StateChanged -= OnState;
        VanController.LaneChanged -= OnLane;
    }

    void OnState(GameState s)
    {
        if (s == GameState.Playing) onGo.Invoke();
        else if (s == GameState.Crashed) onCrash.Invoke();
        else if (s == GameState.Finished) onFinished.Invoke();
    }

    void OnLane(int lane) { onLaneChange.Invoke(); }
}