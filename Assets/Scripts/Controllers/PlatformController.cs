using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformController : MonoBehaviour
{
    public List<BoxSlice> slices;

    void Start()
    {
        slices.ForEach(slice => slice.controller = slice.transform.GetComponent<SubPlatformController>());
    }
}

[System.Serializable]
public class BoxSlice
{
    public SubPlatformController controller;
    public Transform transform;
    public InGameColorType color;
}