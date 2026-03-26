using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class FinishPlatformController : MonoBehaviour
{
    [SerializeField] private Transform flagPole;

    public Transform finishPoint;
    public Transform indicatorRefPoint;
    public InGameColorType colorType;
    public Transform platformTransform;
    public ParticleSystem particle;
    public Transform cameraPositionXRefPoint;

    Vector3 _initFlagPoleRotation;
    Vector3 _targetFlagPoleRotation;
    Tween rotationTween;

    public bool isUp { get; private set; } = false;
    public bool goingUp { get; private set; } = false;
    public bool goingDown { get; private set; } = false;
    public bool isTweenActive => rotationTween != null;

    void Start()
    {
        _initFlagPoleRotation = new Vector3(0f, 0f, 95f);
        _targetFlagPoleRotation = Vector3.zero;

        flagPole.localRotation = Quaternion.Euler(_initFlagPoleRotation);
    }

    public void FlagUp()
    {
        if (rotationTween != null && rotationTween.IsActive())
        {
            rotationTween.Kill();
        }

        rotationTween = flagPole.DOLocalRotate(_targetFlagPoleRotation, 1.5f)
            .SetEase(Ease.OutBack)
            .OnStart(() => 
            {
                goingUp = true;
                goingDown = false;
            })
            .OnComplete(() => 
            {
                isUp = true;
                rotationTween = null;
            });
    }

    public void FlagDown()
    {
        if (rotationTween != null && rotationTween.IsActive())
        {
            rotationTween.Kill();
        }

        rotationTween = flagPole.DOLocalRotate(_initFlagPoleRotation, .5f)
            .OnStart(() =>
            {
                goingUp = false;
                goingDown = true;
            })
            .OnComplete(() =>
            {
                isUp = false;
                rotationTween = null;
            });
    }
}
