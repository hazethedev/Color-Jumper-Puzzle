using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class SpearThrower : MonoBehaviour
{
    public Transform throwPoint;
    public Transform destinationPoint;
    public float initialTime;

    public bool allowed = true;

    public float cooldown = 2f;
    float elapsedTime;

    Quaternion spearRotation;

    void Start()
    {
        Vector3 direction = (destinationPoint.position - throwPoint.position).normalized;
        spearRotation = Quaternion.LookRotation(direction);
        elapsedTime = initialTime;
    }

    void Update()
    {
        if (allowed)
        {
            Utils.WithCooldown(cooldown, ref elapsedTime, Throw);
        }
    }

    public void Throw()
    {
        GameObject spearGO = ObjectPooler.Instance.SpawnFromPool("spear", throwPoint.position, Quaternion.identity, false);
        Spear spear = spearGO.GetComponent<Spear>();
        Transform spearTransform = spearGO.transform;
        //spearTransform.rotation = Quaternion.Euler(0f, 0f, 30f);

        float duration = 4f;
        spear.thrower = this;
        spear.throwingSequence = DOTween.Sequence();

        Tween moveTween = spearTransform.DOMove(destinationPoint.position, duration)
            .SetSpeedBased()
            .SetEase(Ease.OutExpo);

        //Tween rotationTween = spearTransform.DORotate(new Vector3(0f, 0f, 60f), duration, RotateMode.WorldAxisAdd)
        //    .SetSpeedBased()
        //    .SetEase(Ease.OutBack);

        spear.throwingSequence
            .Join(moveTween)
            //.Join(rotationTween)
            .OnStart(() =>
            {
                spearTransform.rotation = /*Quaternion.Euler(0f, 0f, 90f)*/spearRotation;
                spearGO.SetActive(true);
            })
            .OnComplete(() =>
            {
                ObjectPooler.Instance.PushToQueue("spear", spearGO);
            });

    }
}
