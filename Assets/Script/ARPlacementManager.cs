using UnityEngine;

public class ARPlacementManager : MonoBehaviour
{
    public GameObject objectPrefab;

    private Camera mainCam;

    private GameObject currentCube;

    void Start()
    {
        mainCam = Camera.main;

        Debug.Log("ARPlacementManager Started");
    }

    void Update()
    {
        if (Input.touchCount == 0)
            return;

        Touch touch = Input.GetTouch(0);

        if (touch.phase != TouchPhase.Began)
            return;

        Debug.Log("SCREEN TOUCHED");

        if (!DetectionStability.IsStable)
        {
            Debug.Log("NOT STABLE");
            return;
        }

        DetectionResult d = YOLODetector.CurrentDetection;

        if (d == null)
        {
            Debug.Log("NO DETECTION");
            return;
        }

        float centerX = d.x;
        float centerY = d.y;

        Vector3 screenPos =
            new Vector3(
                centerX,
                Screen.height - centerY,
                1.0f);

        Vector3 worldPos =
            mainCam.ScreenToWorldPoint(screenPos);

        if (currentCube != null)
        {
            Destroy(currentCube);
        }

        currentCube = Instantiate(
            objectPrefab,
            worldPos,
            Quaternion.identity);

        Debug.Log(
            $"CUBE SPAWNED AT {worldPos}");
    }
}