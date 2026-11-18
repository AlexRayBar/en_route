using UnityEngine;

public class RotateContinuouslyGlobe : MonoBehaviour
{
    // Degrees per second. Negative Y = counter-clockwise when viewed from above
    private const float SpeedY = 10f;

    void Update()
    {
        transform.Rotate(0f, SpeedY * Time.deltaTime, 0f);
    }
}