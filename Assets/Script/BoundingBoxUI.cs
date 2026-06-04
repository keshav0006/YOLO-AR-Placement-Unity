using UnityEngine;
using UnityEngine.UI;

public class BoundingBoxUI : MonoBehaviour
{
    public RectTransform box;

    public void UpdateBox(float x, float y, float w, float h)
{
    float screenX = (x / 640f) * Screen.width;
    float screenY = (y / 640f) * Screen.height;

    float screenW = (w / 640f) * Screen.width;
    float screenH = (h / 640f) * Screen.height;

    box.gameObject.SetActive(true);

    box.anchoredPosition =
        new Vector2(
            screenX - Screen.width / 2f,
            screenY - Screen.height / 2f);

    box.sizeDelta =
        new Vector2(
            screenW,
            screenH);

    Debug.Log(
        $"SCREEN BOX -> X:{screenX} Y:{screenY} W:{screenW} H:{screenH}");
}
}