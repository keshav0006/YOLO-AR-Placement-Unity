using UnityEngine;

public class DetectionStability : MonoBehaviour
{
    public static bool IsStable = false;

    private float stableTimer = 0f;

    void Update()
    {
        if (YOLODetector.CurrentDetection != null)
        {
            stableTimer += Time.deltaTime;

            if (stableTimer >= 2f)
            {
                IsStable = true;
            }
        }
        else
        {
            stableTimer = 0f;
            IsStable = false;
        }

        Debug.Log(
            $"Stable: {IsStable}  Timer: {stableTimer:F2}");
    }
}