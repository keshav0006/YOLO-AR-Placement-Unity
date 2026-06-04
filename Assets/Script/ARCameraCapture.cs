using UnityEngine;
using UnityEngine.XR.ARFoundation;
using Unity.Collections;
using UnityEngine.XR.ARSubsystems;

public class ARCameraCapture : MonoBehaviour
{
    private ARCameraManager cameraManager;

    public Texture2D latestTexture;

    void Awake()
    {
        cameraManager = GetComponent<ARCameraManager>();
    }

    void Update()
    {
        if (cameraManager == null)
            return;

        if (!cameraManager.TryAcquireLatestCpuImage(out XRCpuImage image))
            return;

        var conversionParams = new XRCpuImage.ConversionParams
        {
            inputRect = new RectInt(0, 0, image.width, image.height),
            outputDimensions = new Vector2Int(image.width, image.height),
            outputFormat = TextureFormat.RGBA32,
            transformation = XRCpuImage.Transformation.MirrorY
        };

        int size = image.GetConvertedDataSize(conversionParams);

        var buffer = new NativeArray<byte>(size, Allocator.Temp);

        image.Convert(conversionParams, buffer);

        if (latestTexture == null ||
            latestTexture.width != image.width ||
            latestTexture.height != image.height)
        {
            latestTexture = new Texture2D(
                image.width,
                image.height,
                TextureFormat.RGBA32,
                false);
        }

        latestTexture.LoadRawTextureData(buffer);
        latestTexture.Apply();

        buffer.Dispose();
        image.Dispose();

        Debug.Log("Camera Frame Captured");
    }
}