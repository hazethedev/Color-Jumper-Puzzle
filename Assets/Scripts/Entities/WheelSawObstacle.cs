using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WheelSawObstacle : BaseObstacle
{
    [SerializeField] private Transform _wheelSawTransform;
    [SerializeField] private float _rotateSpeed;

    void Update()
    {
        _wheelSawTransform.Rotate(new Vector3(0f, 0f, _rotateSpeed * Time.deltaTime * 1f));
    }

    public override void Obstruct(PlayerController player)
    {
        player.Eliminate();
    }
}
