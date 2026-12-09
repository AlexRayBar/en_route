using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState { Intro, Countdown, Playing, Crashed, Finished }

/// One per scene. Flow: Intro (van drives out) -> Countdown (3,2,1) -> Playing -> Crashed / Finished.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Speed")]
    public float startSpeed = 12f;
    public float maxSpeed = 35f;
    public float acceleration = 0.15f; // speed gained per second

    [Header("UI")]
    [Tooltip("Untick if your game has no parcels, to hide the Parcels text.")]
    public bool showParcelCounter = true;
    [Tooltip("Untick this once you use your own progress bar (ProgressBarUI) in your HUD.")]
    public bool showBuiltInProgressBar = true;

    [Header("Arrival / cutscene")]
    [Tooltip("Untick if a cutscene plays on arrival, so a tap doesn't reload the scene.")]
    public bool allowRestartOnFinish = true;
    [Tooltip("Text shown after a crash. Leave empty for none (the game still restarts with a tap or R).")]
    public string crashMessage = "Crashed! Tap or press R to retry";
    [Tooltip("Text shown when the run ends at the destination. Leave empty for none.")]
    public string finishMessage = "Delivery complete! Tap or press R to replay";
    [Tooltip("Hide the score text, distance and built-in bar when the run is finished.")]
    public bool hideHudWhenFinished = false;

    [Header("Countdown")]
    public float countdownFrom = 3f;
    public float goFlashSeconds = 0.7f;

    /// Fired whenever the game changes state (Countdown, Playing, Crashed, Finished).
    public static event System.Action<GameState> StateChanged;

    public GameState State { get; private set; }
    public float Speed { get; private set; }
    public float Distance { get; private set; } // metres travelled along the road path
    public int Parcels { get; private set; }
    public bool IsPlaying => State == GameState.Playing;

    /// 0 to 1 along the road. On a closed loop it restarts each lap.
    public float Progress
    {
        get
        {
            var path = RoadPath.Instance;
            if (path == null || path.Length <= 0f) return 0f;
            return path.closedLoop ? Mathf.Repeat(Distance, path.Length) / path.Length
                                   : Mathf.Clamp01(Distance / path.Length);
        }
    }

    /// Completed laps (closed loops only).
    public int Laps
    {
        get
        {
            var path = RoadPath.Instance;
            return path != null && path.closedLoop && path.Length > 0f ? Mathf.FloorToInt(Distance / path.Length) : 0;
        }
    }

    float countdownTimer;
    float goTimer;
    float endTime;

    void Awake()
    {
        Instance = this;
        Speed = startSpeed;
        State = GameState.Intro;
    }

    void SetState(GameState newState)
    {
        State = newState;
        StateChanged?.Invoke(newState);
    }

    public void BeginCountdown()
    {
        if (State != GameState.Intro) return;
        countdownTimer = countdownFrom;
        SetState(GameState.Countdown);
    }

    void Update()
    {
        switch (State)
        {
            case GameState.Countdown:
                countdownTimer -= Time.deltaTime;
                if (countdownTimer <= 0f)
                {
                    SetState(GameState.Playing);
                    goTimer = goFlashSeconds;
                }
                break;

            case GameState.Playing:
                Speed = Mathf.Min(maxSpeed, Speed + acceleration * Time.deltaTime);
                Distance += Speed * Time.deltaTime;
                if (goTimer > 0f) goTimer -= Time.deltaTime;

                var path = RoadPath.Instance;
                if (path != null && !path.closedLoop && Distance >= path.Length - 2f) Finish();
                break;

            case GameState.Crashed:
            case GameState.Finished:
                bool canRestart = State == GameState.Crashed || allowRestartOnFinish;
                if (canRestart && Time.time - endTime > 0.5f && LaneInput.RestartPressed())
                    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                break;
        }
    }

    public void AddParcel() { Parcels++; }

    public void Crash()
    {
        if (State != GameState.Playing) return;
        SetState(GameState.Crashed);
        endTime = Time.time;
    }

    /// Call this when the van reaches its destination (for example from a trigger zone).
    /// Stops the van and the run, removes leftover obstacles, and leaves the scene free for a cutscene.
    public void Arrive()
    {
        if (State != GameState.Playing) return;
        Finish();
        ClearWorldObjects();
    }

    void ClearWorldObjects()
    {
        var all = new System.Collections.Generic.List<WorldObject>(WorldObject.Active);
        foreach (var o in all)
            if (o != null && o.kind != WorldObject.Kind.Scenery) Destroy(o.gameObject);
    }

    void Finish()
    {
        if (State != GameState.Playing) return;
        SetState(GameState.Finished);
        endTime = Time.time;
    }

    // Placeholder UI so you can test without building a Canvas.
    void OnGUI()
    {
        int small = Mathf.RoundToInt(Screen.height * 0.04f);
        int big = Mathf.RoundToInt(Screen.height * 0.22f);
        var hud = new GUIStyle(GUI.skin.label) { fontSize = small, fontStyle = FontStyle.Bold };
        var huge = new GUIStyle(GUI.skin.label) { fontSize = big, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        var full = new Rect(0, 0, Screen.width, Screen.height);

        if (State == GameState.Finished && hideHudWhenFinished) return;

        if (showBuiltInProgressBar && State != GameState.Intro) DrawProgressBar();

        if (State == GameState.Playing || State == GameState.Crashed || State == GameState.Finished)
        {
            if (showParcelCounter)
                GUI.Label(new Rect(20, 20 + small * 1.6f, 600, small * 2), "Parcels: " + Parcels, hud);
        }

        if (State == GameState.Countdown) GUI.Label(full, Mathf.CeilToInt(countdownTimer).ToString(), huge);
        else if (State == GameState.Playing && goTimer > 0f) GUI.Label(full, "GO!", huge);
        else if (State == GameState.Crashed && !string.IsNullOrEmpty(crashMessage))
            GUI.Label(new Rect(20, 20 + small * 3.4f, Screen.width, small * 2), crashMessage, hud);
        else if (State == GameState.Finished && !string.IsNullOrEmpty(finishMessage))
            GUI.Label(new Rect(20, 20 + small * 3.4f, Screen.width, small * 2), finishMessage, hud);
    }

    // Thin bar along the top of the screen: filled part = how far along the road you are.
    void DrawProgressBar()
    {
        float margin = 20f;
        float w = Screen.width - margin * 2f;
        float h = Mathf.Max(6f, Screen.height * 0.012f);
        var bg = new Rect(margin, 6f, w, h);
        var fill = new Rect(margin, 6f, w * Progress, h);

        var old = GUI.color;
        GUI.color = new Color(0f, 0f, 0f, 0.45f);
        GUI.DrawTexture(bg, Texture2D.whiteTexture);
        GUI.color = new Color(1f, 0.79f, 0.16f, 1f); // yellow
        GUI.DrawTexture(fill, Texture2D.whiteTexture);

        // Marker showing where the van is.
        float m = h * 1.8f;
        GUI.color = Color.white;
        GUI.DrawTexture(new Rect(margin + w * Progress - m * 0.5f, 6f + h * 0.5f - m * 0.5f, m, m), Texture2D.whiteTexture);
        GUI.color = old;
    }
}
