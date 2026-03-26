using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class Onboard : MonoBehaviour
{
    [SerializeField] private Image panel;
    [SerializeField] private Image sliceMask;
    [SerializeField] private Image circleMask;
    [SerializeField] private Image masked;
    [SerializeField] private RectTransform handParent;
    [SerializeField] private RectTransform handRefPoint;

    [SerializeField] private InGameEventChannel _inGameEventChannel;

    Vector3 circleMaskInitScale;
    Sequence onboardingSequence;

    void Awake()
    {
        if (JSONDataManager.Instance.data.onboardingDone)
        {
            Destroy(gameObject);
        }

        _inGameEventChannel.LevelStartedEvent += OnLevelStarted;
        _inGameEventChannel.ColorSelectEvent += OnColorSelect;

        panel.gameObject.SetActive(false);
    }

    void Start()
    {
        circleMaskInitScale = circleMask.rectTransform.localScale;

        circleMask.rectTransform.localScale = Vector3.one * 13f;
        handParent.gameObject.SetActive(false);
    }

    void OnDestroy()
    {
        _inGameEventChannel.LevelStartedEvent -= OnLevelStarted;
        _inGameEventChannel.ColorSelectEvent -= OnColorSelect;
    }

    void OnLevelStarted()
    {
        onboardingSequence = DOTween.Sequence();

        Tween circleMaskScaleDownTween = circleMask.rectTransform.DOScale(circleMaskInitScale, 1.5f);
        Tween circleMaskScaleDisappearTween = circleMask.rectTransform.DOScale(Vector3.zero, .5f);

        onboardingSequence.Append(circleMaskScaleDownTween).Append(circleMaskScaleDisappearTween)
            .OnStart(() =>
            {
                panel.gameObject.SetActive(true);
            })
            .OnComplete(() =>
            {
                handParent.position = handRefPoint.position;
                handParent.localRotation = Quaternion.Euler(180f, 0f, 0f);
                handParent.gameObject.SetActive(true);
            });
    }

    void OnColorSelect(InGameMaterial igm)
    {
        PlatformController platform = PlatformManager.Instance.platforms[0];

        if (platform.slices[0].color == igm.colorType)
        {
            if (onboardingSequence != null && onboardingSequence.IsActive())
            {
                onboardingSequence.Kill();
            }

            onboardingSequence = DOTween.Sequence();

            Tween sliceMaskScaleXTween = sliceMask.rectTransform.DOScaleX(0f, .25f)
                .OnComplete(() =>
                {
                    sliceMask.gameObject.SetActive(false);
                    handParent.gameObject.SetActive(false);
                });

            Tween circleMaskScaleUpTween = circleMask.rectTransform.DOScale(Vector3.one * 13f, 1f)
                .OnStart(() => circleMask.gameObject.SetActive(true));

            onboardingSequence.Append(sliceMaskScaleXTween).Append(circleMaskScaleUpTween)
                .OnComplete(() => 
                {
                    JSONDataManager.Instance.data.onboardingDone = true;
                    JSONDataManager.Instance.SaveData();
                    Destroy(gameObject);
                });
        }
    }
}
