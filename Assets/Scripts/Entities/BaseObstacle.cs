using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseObstacle : MonoBehaviour
{
    protected virtual void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out PlayerController player))
        {
            CameraController.Instance.StartFailSequence(
                onStart: () => Obstruct(player),
                onComplete: () => GameManager.Instance.EndLevel(false)
            );
        }
    }

    public abstract void Obstruct(PlayerController player);
}
