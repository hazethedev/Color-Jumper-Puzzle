using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UILineController : Singleton<UILineController>
{
    [SerializeField] private LineRenderer lineRenderer;
    Vector3[] points;

    Material material;
    Color initColor = Color.white;
    Color currentColor;

    void Start()
    {
        material = GetComponent<Renderer>().sharedMaterial;

        currentColor = initColor;
        material.color = currentColor;
    }

    public void SetupLine(params Vector3[] points)
    {
        lineRenderer.positionCount = points.Length;
        this.points = points;
    }

    public void SetColor(Color color)
    {
        currentColor = color;
        material.color = currentColor;
    }

    public void ResetColor()
    {
        currentColor = initColor;
        material.color = currentColor;
    }

    public void Clear()
    {
        lineRenderer.positionCount = 0;
        this.points = null;
    }

    void Update()
    {
        if (points != null)
        {
            for (int i = 0; i < points.Length; i++)
            {
                lineRenderer.SetPosition(i, points[i]);
            }
        }
    }
}
