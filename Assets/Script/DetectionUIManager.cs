using UnityEngine;

public class DetectionUIManager : MonoBehaviour
{
    public BoundingBoxUI boundingBoxUI;

    void Update()
    {
        if (YOLODetector.CurrentDetection == null)
        {
            Debug.Log("NO DETECTION");
            return;
        }

        DetectionResult d = YOLODetector.CurrentDetection;

        Debug.Log(
            $"UI RECEIVED -> X:{d.x} Y:{d.y} W:{d.width} H:{d.height}");

        boundingBoxUI.UpdateBox(
            d.x,
            d.y,
            d.width,
            d.height);
    }
}