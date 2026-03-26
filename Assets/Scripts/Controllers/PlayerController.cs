using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Animations;
using DG.Tweening;

public class PlayerController : Singleton<PlayerController>
{
    [SerializeField] private Transform playerParent;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Transform rayStartPoint;
    [SerializeField] private Animator _animator;
    [SerializeField] private Collider _coreCollider;
    [SerializeField] private Collider[] ragdollParts;
    [SerializeField] private Collider spineCollider;
    [SerializeField] private Material playerCoreMaterial;
    [SerializeField] private Color initColor;
    [SerializeField] private Transform smokePuffRefPoint;
    [SerializeField] private Transform _trail;

    [SerializeField] private InGameEventChannel inGameEventChannel;
    bool isSnappable = false;
    public bool IsSnappable { get { return isSnappable; } set { isSnappable = value; } }
    Sequence snapSequence;
    public Sequence SnapSequence => snapSequence;

    public Transform PlayerParent => playerParent;
    public Transform PlayerTransform => playerTransform;
    public Transform RayStartPoint => rayStartPoint;

    public int keyCollected { get; private set; }
    public bool canFinish => !GameManager.Instance.dependsCollectKey || (keyCollected >= GameManager.Instance.keyCountToWin);

    Color currentColor;
    Tween colorTween;

    protected override void Awake()
    {
        inGameEventChannel.ColorSelectEvent += OnColorSelect;
        //inGameEventChannel.ColorChangedEvent += OnColorChanged;
        inGameEventChannel.OverColorEvent += OnOverColor;
    }

    void OnDestroy()
    {
        inGameEventChannel.ColorSelectEvent -= OnColorSelect;
        //inGameEventChannel.ColorChangedEvent -= OnColorChanged;
        inGameEventChannel.OverColorEvent -= OnOverColor;
    }

    void Start()
    {
        rayDistance = GameManager.Instance.rayDistance == -1 ? rayDistance : GameManager.Instance.rayDistance;
        DisableRagdoll();
        isSnappable = true;
        //initColor = playerCoreMaterial.color;
        playerCoreMaterial.color = initColor;
        currentColor = initColor;
    }

    void OnOverColor(InGameMaterial igm)
    {
        if (!isSnappable)
            return;

        if (Physics.CheckSphere(rayStartPoint.position, finishDistance, LayerMask.GetMask("Finish")) && canFinish && playerParent.parent.TryGetComponent(out SubPlatformController sub) && sub.locateType != PlatformLocateType.Bottom)
        {
            FinishPlatformController finish = GameManager.Instance.finishController;

            if (finish.colorType == igm.colorType)
            {
                if (finish.isTweenActive)
                {
                    if (finish.goingDown)
                    {
                        finish.FlagUp();
                    }
                }
                else
                {
                    if (!finish.isUp)
                    {
                        finish.FlagUp();
                    }
                }
                UIManager.Instance.IndicateFinishPlatform();
                CameraController.Instance.ResetCameraHolderPosition();
                if (currentPlatform)
                {
                    currentPlatform.ResetScale();
                    currentPlatform = null;
                }
                return;
            }
            else
            {
                if (finish.isTweenActive)
                {
                    if (finish.goingUp)
                    {
                        finish.FlagDown();
                        UIManager.Instance.DeIndicateFinishPlatform();
                    }
                }
                else
                {
                    if (finish.isUp)
                    {
                        finish.FlagDown();
                        UIManager.Instance.DeIndicateFinishPlatform();
                    }
                }
            }
        }

        List<PlatformController> platforms = PlatformManager.Instance.FindPlatformsContainingColor(igm.colorType);
        List<SubPlatformController> subPlatforms = new List<SubPlatformController>();

        foreach (PlatformController platform in platforms)
        {
            if (Vector3.Distance(playerParent.position, platform.transform.position) > rayDistance)
                continue;

            foreach (BoxSlice slice in platform.slices)
            {
                if (slice.color == igm.colorType)
                {
                    subPlatforms.Add(slice.controller);
                }
            }
        }

        float nearest = 99f;
        SubPlatformController nearestPlatform = null;

        foreach (SubPlatformController subPlatform in subPlatforms)
        {
            Vector3 dir = (subPlatform.surfacePoint.position - rayStartPoint.position).normalized;

            if (Physics.Raycast(rayStartPoint.position, dir, out RaycastHit hit, rayDistance, LayerMask.GetMask("Slice", "Blocker"), QueryTriggerInteraction.Ignore))
            {
                if (hit.collider.TryGetComponent(out SubPlatformController hitSubPlatform))
                {
                    if (hitSubPlatform.colorType != ColorManager.Instance.GetInactiveColor() && hitSubPlatform.colorType == igm.colorType)
                    {
                        float distance = Vector3.Distance(playerParent.position, hit.point);
                        if (distance < nearest)
                        {
                            if (!subPlatformSnappedOn || (subPlatformSnappedOn && !subPlatformSnappedOn.subPlatformsNotAllowedToSnap.Contains(hitSubPlatform)))
                            {
                                nearest = distance;
                                nearestPlatform = hitSubPlatform;
                            }
                        }
                    }
                }
            }
        }

        if (nearestPlatform)
        {
            if (!currentPlatform)
            {
                currentPlatform = nearestPlatform;
                currentPlatform.MakeBiggerWithLerp(Vector3.one * 1.05f);
                UIManager.Instance.IndicateSubPlatform(currentPlatform);
                //CameraController.Instance.ChangeOrtographicSize(25f);
                if (playerParent.position.y - currentPlatform.transform.position.y >= 5f)
                {
                    CameraController.Instance.ChangeCameraHolderPositionY(-10f);
                }
                Taptic.Light();
                //FadeSelfColor(ColorManager.Instance.GetMaterial(nearestPlatform.colorType).material.color);
            }

            if (currentPlatform && currentPlatform != nearestPlatform)
            {
                UIManager.Instance.DeIndicateSubPlatform();
                //CameraController.Instance.ResetOrtographicSize();
                CameraController.Instance.ResetCameraHolderPosition();
                UILineController.Instance.ResetColor();
                currentPlatform.ResetScale();
                currentPlatform = nearestPlatform;
                currentPlatform.MakeBiggerWithLerp(Vector3.one * 1.05f);
                UIManager.Instance.IndicateSubPlatform(currentPlatform);
                //CameraController.Instance.ChangeOrtographicSize(25f);
                if (playerParent.position.y > currentPlatform.transform.position.y + 5f)
                {
                    CameraController.Instance.ChangeCameraHolderPositionY(-10f);
                }
            }
        }
        else
        {
            if (currentPlatform)
            {
                UIManager.Instance.DeIndicateSubPlatform();
                UIManager.Instance.DeIndicateFinishPlatform();
                //CameraController.Instance.ResetOrtographicSize();
                CameraController.Instance.ResetCameraHolderPosition();
                UILineController.Instance.ResetColor();
                currentPlatform.ResetScale();
                currentPlatform = null;
                //StopColorFading();
            }
        }
    }

    SubPlatformController currentPlatform;
    SubPlatformController subPlatformSnappedOn;
    // renk deðiþti ama seçilmedi!
    void OnColorChanged(InGameMaterial previous, InGameMaterial current)
    {
        //if (!isSnappable)
        //    return;

        if (Physics.CheckSphere(rayStartPoint.position, finishDistance, LayerMask.GetMask("Finish")) && canFinish && playerParent.parent.TryGetComponent(out SubPlatformController sub) && sub.locateType != PlatformLocateType.Bottom)
        {
            FinishPlatformController finish = GameManager.Instance.finishController;

            if (finish.colorType == current.colorType)
            {
                if (finish.isTweenActive)
                {
                    if (finish.goingDown)
                    {
                        finish.FlagUp();
                    }
                }
                else
                {
                    if (!finish.isUp)
                    {
                        finish.FlagUp();
                    }
                }
                UIManager.Instance.IndicateFinishPlatform();
                return;
            }
            else
            {
                if (finish.isTweenActive)
                {
                    if (finish.goingUp)
                    {
                        finish.FlagDown();
                    }
                }
                else
                {
                    if (finish.isUp)
                    {
                        finish.FlagDown();
                    }
                }
                UIManager.Instance.DeIndicateFinishPlatform();
            }
        }

        List<PlatformController> platforms = PlatformManager.Instance.FindPlatformsContainingColor(current.colorType);
        List<SubPlatformController> subPlatforms = new List<SubPlatformController>();

        foreach (PlatformController platform in platforms)
        {
            if (Vector3.Distance(playerParent.position, platform.transform.position) > rayDistance)
                continue;

            foreach (BoxSlice slice in platform.slices)
            {
                if (slice.color == current.colorType)
                {
                    subPlatforms.Add(slice.controller);
                }
            }
        }

        float nearest = 99f;
        SubPlatformController nearestPlatform = null;

        foreach (SubPlatformController subPlatform in subPlatforms)
        {
            Vector3 dir = (subPlatform.surfacePoint.position - rayStartPoint.position).normalized;

            if (Physics.Raycast(rayStartPoint.position, dir, out RaycastHit hit, rayDistance, LayerMask.GetMask("Slice", "Blocker"), QueryTriggerInteraction.Ignore))
            {
                if (hit.collider.TryGetComponent(out SubPlatformController hitSubPlatform))
                {
                    if (hitSubPlatform.colorType != ColorManager.Instance.GetInactiveColor() && hitSubPlatform.colorType == current.colorType)
                    {
                        float distance = Vector3.Distance(playerParent.position, hit.point);
                        if (distance < nearest)
                        {
                            if (!subPlatformSnappedOn || (subPlatformSnappedOn && !subPlatformSnappedOn.subPlatformsNotAllowedToSnap.Contains(hitSubPlatform)))
                            {
                                nearest = distance;
                                nearestPlatform = hitSubPlatform;
                            }
                        }
                    }
                }
            }
        }

        if (nearestPlatform)
        {
            if (!currentPlatform)
            {
                currentPlatform = nearestPlatform;
                currentPlatform.MakeBiggerWithLerp(Vector3.one * 1.05f);
                UIManager.Instance.IndicateSubPlatform(currentPlatform);
                //CameraController.Instance.ChangeOrtographicSize(25f);
                if (playerParent.position.y - currentPlatform.transform.position.y >= 5f)
                {
                    CameraController.Instance.ChangeCameraHolderPositionY(-10f);
                }
                Taptic.Light();
                //FadeSelfColor(ColorManager.Instance.GetMaterial(nearestPlatform.colorType).material.color);
            }

            if (currentPlatform && currentPlatform != nearestPlatform)
            {
                UIManager.Instance.DeIndicateSubPlatform();
                //CameraController.Instance.ResetOrtographicSize();
                CameraController.Instance.ResetCameraHolderPosition();
                UILineController.Instance.ResetColor();
                currentPlatform.ResetScale();
                currentPlatform = nearestPlatform;
                currentPlatform.MakeBiggerWithLerp(Vector3.one * 1.05f);
                UIManager.Instance.IndicateSubPlatform(currentPlatform);
                //CameraController.Instance.ChangeOrtographicSize(25f);
                if (playerParent.position.y > currentPlatform.transform.position.y + 5f)
                {
                    CameraController.Instance.ChangeCameraHolderPositionY(-10f);
                }
            }
        }
        else
        {
            if (currentPlatform)
            {
                UIManager.Instance.DeIndicateSubPlatform();
                //CameraController.Instance.ResetOrtographicSize();
                CameraController.Instance.ResetCameraHolderPosition();
                UILineController.Instance.ResetColor();
                currentPlatform.ResetScale();
                currentPlatform = null;
                //StopColorFading();
            }
        }
    }

    float rayDistance = 30f;
    float finishDistance = 15f;
    void OnColorSelect(InGameMaterial igm)
    {
        if (!isSnappable)
            return;

        if (Physics.CheckSphere(rayStartPoint.position, finishDistance, LayerMask.GetMask("Finish")) && canFinish && playerParent.parent.TryGetComponent(out SubPlatformController sub) && sub.locateType != PlatformLocateType.Bottom)
        {
            FinishPlatformController finish = GameManager.Instance.finishController;

            if (finish.colorType == igm.colorType)
            {
                float height = finish.finishPoint.position.y - playerParent.position.y;
                Vector3 playerFinishRotation = Vector3.zero;

                Sequence jumpSequence = DOTween.Sequence();

                Tween jumpTween = playerParent.DOMoveY(playerParent.position.y + (height * 1.75f), .75f);
                Tween posXTween = playerParent.DOMoveX(finish.finishPoint.position.x, .75f);
                Tween rotationTween = playerParent.DORotate(playerFinishRotation, 1.5f);
                Tween fallTween = playerParent.DOMoveY(finish.finishPoint.position.y + 2f, .75f);

                jumpSequence.Insert(0f, jumpTween).Insert(0f, posXTween).Insert(0f, rotationTween).Insert(.5f, fallTween)
                    .OnStart(() =>
                    {
                        if (!GameManager.Instance.finishController.isUp && !GameManager.Instance.finishController.goingUp)
                        {
                            GameManager.Instance.finishController.FlagUp();
                        }
                        UIManager.Instance.DeIndicateFinishPlatform();

                        playerParent.parent = null;
                        _animator.speed = 1f;
                        isSnappable = false;
                        _animator.SetTrigger("_flip");

                        Color subPlatformColor = ColorManager.Instance.GetMaterial(igm.colorType).material.color;
                        subPlatformColor.a = 75f / 255f;

                        foreach (ParticleSystem trailChild in _trail.GetComponentsInChildren<ParticleSystem>())
                        {
                            ParticleSystem.MainModule main = trailChild.main;
                            main.startColor = subPlatformColor;
                            ParticleSystem.ColorOverLifetimeModule colorOverLifetime = trailChild.colorOverLifetime;
                            colorOverLifetime.color = subPlatformColor;
                        }
                    })
                    .OnComplete(() =>
                    {
                        _animator.speed = 2f;
                        _animator.SetTrigger("_dance");
                        GameManager.Instance.EndLevel();
                        Taptic.Medium();
                    });

                return;
            }
        }

        List<PlatformController> platforms = PlatformManager.Instance.FindPlatformsContainingColor(igm.colorType);
        List<SubPlatformController> subPlatforms = new List<SubPlatformController>();

        foreach (PlatformController platform in platforms)
        {
            if (Vector3.Distance(playerParent.position, platform.transform.position) > rayDistance)
                continue;

            foreach (BoxSlice slice in platform.slices)
            {
                if (slice.color == igm.colorType)
                {
                    subPlatforms.Add(slice.controller);
                }
            }
        }

        float nearest = 99f;
        SubPlatformController nearestPlatform = null;

        foreach (SubPlatformController subPlatform in subPlatforms)
        {
            Vector3 dir = (subPlatform.surfacePoint.position - rayStartPoint.position).normalized;

            if (Physics.Raycast(rayStartPoint.position, dir, out RaycastHit hit, rayDistance, LayerMask.GetMask("Slice", "Blocker"), QueryTriggerInteraction.Ignore))
            {
                if (hit.collider.TryGetComponent(out SubPlatformController hitSubPlatform) && hitSubPlatform.isGrabbable)
                {
                    if (hitSubPlatform.colorType != ColorManager.Instance.GetInactiveColor() && hitSubPlatform.colorType == igm.colorType)
                    {
                        float distance = Vector3.Distance(playerParent.position, hit.point);
                        if (distance < nearest)
                        {
                            if (!subPlatformSnappedOn || (subPlatformSnappedOn && !subPlatformSnappedOn.subPlatformsNotAllowedToSnap.Contains(hitSubPlatform)))
                            {
                                nearest = distance;
                                nearestPlatform = hitSubPlatform;
                            }
                        }
                    }
                }
            }
        }

        if (nearestPlatform)
        {
            if (currentPlatform)
            {
                UIManager.Instance.DeIndicateSubPlatform();
                currentPlatform = null;
                StopColorFading();
            }
            CameraController.Instance.ResetOrtographicSize();
            CameraController.Instance.ResetCameraHolderPosition();
            nearestPlatform.ResetScale();
            Snap(nearestPlatform.surfacePoint.position, nearestPlatform, nearestPlatform.locateType);
        }
    }

    public void Snap(Vector3 position, SubPlatformController subPlatform, PlatformLocateType locateType)
    {
        if (snapSequence != null && snapSequence.IsActive())
        {
            snapSequence.Kill();
        }

        float sequenceDuration = .5f;
        snapSequence = DOTween.Sequence();

        Tween parentMoveTween = playerParent.DOMove(position, sequenceDuration)
            .SetSpeedBased()
            .SetEase(Ease.InOutSine);
        Tween parentRotationTween = playerParent.DORotate(CalculateRotation(locateType).eulerAngles, sequenceDuration)
            .OnComplete(() => Taptic.Medium());

        // box anim
        Vector3 dir = Vector3.zero;

        switch (subPlatform.locateType)
        {
            case PlatformLocateType.Top:
                dir = Vector3.down;
                break;
            case PlatformLocateType.Right:
                dir = Vector3.left;
                break;
            case PlatformLocateType.Left:
                dir = Vector3.right;
                break;
            case PlatformLocateType.Bottom:
                dir = Vector3.up;
                break;
        }

        dir = subPlatform.ParentController.transform.InverseTransformDirection(dir);

        Tween firstSliceTween = subPlatform.transform.DOPunchPosition(dir * .25f, .5f, 1, .1f)
            .OnStart(() => 
            {
                Color subPlatformColor = ColorManager.Instance.GetMaterial(subPlatform.colorType).material.color;
                subPlatformColor.a = 75f / 255f;
                subPlatform.MakeUnGrabbable();
                playerParent.parent = subPlatform.transform;

                GameObject smokePuffParticleGO = ObjectPooler.Instance.SpawnFromPool("smokePuffParticle", smokePuffRefPoint.position, smokePuffRefPoint.rotation, false);
                ParticleSystem smokePuffParticle = smokePuffParticleGO.GetComponent<ParticleSystem>();

                ParticleSystem.MainModule main = smokePuffParticle.main;
                main.startColor = subPlatformColor;
                smokePuffParticleGO.SetActive(true);
                smokePuffParticle.Play();
                StartCoroutine(Utils.PushObjectToPool("smokePuffParticle", smokePuffParticleGO, 1.5f));
            });

        snapSequence
            .Join(parentMoveTween)
            .Join(parentRotationTween)
            .Insert(sequenceDuration, firstSliceTween)
            .OnStart(() => 
            {
                isSnappable = false;
                _animator.speed = 3f;
                _animator.SetTrigger("_flyOut");

                Color subPlatformColor = ColorManager.Instance.GetMaterial(subPlatform.colorType).material.color;
                subPlatformColor.a = 75f / 255f;

                foreach (ParticleSystem trailChild in _trail.GetComponentsInChildren<ParticleSystem>())
                {
                    ParticleSystem.MainModule main = trailChild.main;
                    main.startColor = subPlatformColor;
                    ParticleSystem.ColorOverLifetimeModule colorOverLifetime = trailChild.colorOverLifetime;
                    colorOverLifetime.color = subPlatformColor;
                }

                //playerParent.parent = subPlatform.transform;
            })
            .OnComplete(() => 
            {
                subPlatformSnappedOn = subPlatform;
                //playerParent.parent = subPlatform.transform;
                _animator.speed = 1f;
                _animator.SetTrigger("_idle");
                isSnappable = true;
            });
    }

    public void CollectKey(Key key)
    {
        keyCollected++;

        UIManager.Instance.PlayStarAnim(key.transform.position);
        key.transform.parent.gameObject.SetActive(false);
    }

    public void Eliminate()
    {
        isSnappable = false;
        EnableRagdoll();
        if (snapSequence != null && snapSequence.IsActive())
        {
            snapSequence.Kill();
        }
    }

    void FadeSelfColor(Color color)
    {
        if (colorTween != null && colorTween.IsActive())
        {
            colorTween.Kill();
        }

        colorTween = DOVirtual.Color(currentColor, color, .5f, color => playerCoreMaterial.color = color)
            .SetLoops(-1, LoopType.Yoyo)
            .OnKill(() => playerCoreMaterial.color = currentColor);
    }

    void StopColorFading()
    {
        if (colorTween != null)
        {
            colorTween.Kill();
            colorTween = null;
        }
    }

    Quaternion CalculateRotation(PlatformLocateType locateType)
    {
        Quaternion rotation = Quaternion.identity;

        switch (locateType)
        {
            case PlatformLocateType.Top:
                rotation = Quaternion.Euler(90f, 0f, 90f);
                break;
            case PlatformLocateType.Bottom:
                rotation = Quaternion.Euler(-90f, 0f, 90f);
                break;
            case PlatformLocateType.Left:
                rotation = Quaternion.Euler(0f, 90f, 0f);
                break;
            case PlatformLocateType.Right:
                rotation = Quaternion.Euler(0f, -90f, 0f);
                break;
        }

        return rotation;
    }

    public void PreventKilledByASpear(Transform spearTransform, Spear spear)
    {
        Eliminate();
        _trail.gameObject.SetActive(false);
        ColorPicker.Instance.enabled = false;



        spineCollider.transform.parent = spear.stuckPointRef;
        spineCollider.transform.DOLocalMove(Vector3.zero, .25f);
        spineCollider.attachedRigidbody.constraints = RigidbodyConstraints.FreezeAll;
        //bloodFlowing.Play();
    }

    #region Ragdoll

    void EnableRagdoll()
    {
        _animator.enabled = false;

        foreach (Collider ragdollPart in ragdollParts)
        {
            ragdollPart.isTrigger = false;
            ragdollPart.attachedRigidbody.isKinematic = false;
        }
    }

    void DisableRagdoll()
    {
        foreach (Collider ragdollPart in ragdollParts)
        {
            ragdollPart.attachedRigidbody.isKinematic = true;
            ragdollPart.isTrigger = true;
        }

        _animator.enabled = true;
    }

    #endregion
}
