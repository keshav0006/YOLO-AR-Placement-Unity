using UnityEngine;
using Unity.Sentis;

public class YOLODetector : MonoBehaviour
{
    public ModelAsset yoloModel;

    public static DetectionResult CurrentDetection;

    private Model runtimeModel;
    private Worker worker;
    private ARCameraCapture cameraCapture;

    void Start()
    {
        Debug.Log("YOLO Start");

        runtimeModel = ModelLoader.Load(yoloModel);
        Debug.Log("Model Loaded");

        worker = new Worker(runtimeModel, BackendType.GPUCompute);
        Debug.Log("Worker Created");

        cameraCapture = FindObjectOfType<ARCameraCapture>();

        if (cameraCapture == null)
        {
            Debug.LogError("ARCameraCapture not found!");
            return;
        }

        InvokeRepeating(nameof(RunYOLO), 3f, 1f);
    }

    void RunYOLO()
    {
        if (cameraCapture.latestTexture == null)
        {
            Debug.Log("No Camera Texture");
            return;
        }

        try
        {
            Tensor<float> inputTensor =
                TextureConverter.ToTensor(
                    cameraCapture.latestTexture,
                    640,
                    640,
                    3);

            worker.Schedule(inputTensor);

            Tensor<float> output =
                worker.PeekOutput() as Tensor<float>;

            var cpuOutput = output.ReadbackAndClone();

            float bestScore = 0f;
            int bestIndex = -1;

            for (int i = 0; i < 25200; i++)
            {
                float score = cpuOutput[0, i, 4];

                if (score > bestScore)
                {
                    bestScore = score;
                    bestIndex = i;
                }
            }

            if (bestIndex >= 0)
{
    float x = cpuOutput[0, bestIndex, 0];
    float y = cpuOutput[0, bestIndex, 1];
    float w = cpuOutput[0, bestIndex, 2];
    float h = cpuOutput[0, bestIndex, 3];

    float bestClassScore = 0f;
    int bestClass = -1;

    for (int c = 5; c < 85; c++)
    {
        float classScore = cpuOutput[0, bestIndex, c];

        if (classScore > bestClassScore)
        {
            bestClassScore = classScore;
            bestClass = c - 5;
        }
    }

    CurrentDetection = new DetectionResult()
    {
        x = x,
        y = y,
        width = w,
        height = h,
        score = bestScore,
        classId = bestClass
    };

    Debug.Log("========== DETECTION ==========");
    Debug.Log($"SCREEN = {Screen.width} x {Screen.height}");
    Debug.Log($"CLASS = {bestClass}");
    Debug.Log($"SCORE = {bestScore}");
    Debug.Log($"X = {x}");
    Debug.Log($"Y = {y}");
    Debug.Log($"W = {w}");
    Debug.Log($"H = {h}");
    Debug.Log("===============================");
}

            cpuOutput.Dispose();
            inputTensor.Dispose();
        }
        catch (System.Exception e)
        {
            Debug.LogError(e);
        }
    }

    void OnDestroy()
    {
        worker?.Dispose();
    }
}