using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TextureOffsetMover : MonoBehaviour
{
    [SerializeField] private Material material;
    [SerializeField] private float speed;

    void Update()
    {
        material.mainTextureOffset = new Vector2(speed * Time.time, material.mainTextureOffset.y);      
    }
}
