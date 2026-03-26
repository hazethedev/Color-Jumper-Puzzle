using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class ColorPicker : Singleton<ColorPicker>
{
    public Image debugImage;

    [SerializeField] private RectTransform spectrumRectTransform;
    [SerializeField] private Camera _camera;
    public Color outColor;

    [Header("Events")]
    public ColorPickerEvent OverColorEvent;
    public ColorPickerEvent ColorSelectEvent;

    Texture2D spectrumTexture;
    Color currentColor;

    public RectTransform SpectrumRectTransform => spectrumRectTransform;

    void Start()
    {
        spectrumRectTransform = spectrumRectTransform == null ? GetComponent<RectTransform>() : spectrumRectTransform;
        spectrumTexture = spectrumRectTransform.GetComponent<Image>().mainTexture as Texture2D;
        currentColor = outColor;
    }

    void FixedUpdate()
    {
        if (RectTransformUtility.RectangleContainsScreenPoint(spectrumRectTransform, Input.mousePosition, _camera))
        {
            if (Input.GetMouseButton(0))
            {
                RectTransformUtility.ScreenPointToLocalPointInRectangle(spectrumRectTransform, Input.mousePosition, _camera, out Vector2 delta);

                float width = spectrumRectTransform.rect.width;
                float height = spectrumRectTransform.rect.height;
                delta += new Vector2(width * .5f, height * .5f);

                float x = Mathf.Clamp(delta.x / width, 0f, 1f);
                float y = Mathf.Clamp(delta.y / height, 0f, 1f);

                int textureX = Mathf.RoundToInt(x * spectrumTexture.width);
                int textureY = Mathf.RoundToInt(y * spectrumTexture.height);

                currentColor = spectrumTexture.GetPixel(textureX, textureY);

                OverColorEvent?.Invoke(currentColor);
            }
            
        }
        else
        {
            currentColor = outColor;
            debugImage.color = currentColor;
        }
    }

    void Update()
    {
        if (Input.GetMouseButtonUp(0))
        {
            debugImage.color = currentColor;

            if (currentColor == outColor)
                return;

            ColorSelectEvent?.Invoke(currentColor);
        }
    }
}

[System.Serializable]
public class ColorPickerEvent : UnityEvent<Color>
{

}
