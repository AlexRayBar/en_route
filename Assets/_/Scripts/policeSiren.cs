using UnityEngine;

public class PoliceSiren : MonoBehaviour
{
    public Material redSiren;
    public Material blueSiren;
    [ColorUsage(false, true)] public Color redGlow = Color.red * 4f;
    [ColorUsage(false, true)] public Color blueGlow = Color.blue * 4f;
    public float blinkTime = 0.25f;

    void Start()
    {
        redSiren.EnableKeyword("_EMISSION");
        blueSiren.EnableKeyword("_EMISSION");
    }

    void Update()
    {
        bool redOn = Mathf.Repeat(Time.time, blinkTime * 2f) < blinkTime;
        redSiren.SetColor("_EmissionColor", redOn ? redGlow : Color.black);
        blueSiren.SetColor("_EmissionColor", redOn ? Color.black : blueGlow);
    }
}