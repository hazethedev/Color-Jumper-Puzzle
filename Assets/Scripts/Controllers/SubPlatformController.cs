using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class SubPlatformController : MonoBehaviour
{
    public List<SubPlatformController> subPlatformsNotAllowedToSnap;
    [Space(15)]
    [SerializeField] private PlatformController parentController;
    [SerializeField] private PlatformLocateType _locateType;
    [SerializeField] private Transform movePoint;
    public Transform surfacePoint;
    public bool isGrabbable = true;
    public InGameColorType colorType;
    public PlatformLocateType locateType => _locateType;

    public PlatformController ParentController => parentController;

    Transform _transform;
    Vector3 targetScale;
    Vector3 initPosition;
    Vector3 localMovePoint;
    Vector3 initScale;
    Tween moveTween;

    void Start()
    {
        colorType = parentController.slices.Find(slice => slice.transform == transform).color;
        _transform = transform;
        initPosition = _transform.localPosition;
        localMovePoint = _transform.parent.InverseTransformPoint(movePoint.position);
        initScale = _transform.localScale;
        targetScale = initScale;
    }

    void Update()
    {
        _transform.localScale = Vector3.Lerp(_transform.localScale, targetScale, 20f * Time.deltaTime);
    }

    public void MakeUnGrabbable()
    {
        isGrabbable = false;

        parentController.slices.Find(slice => slice.transform == transform).color = ColorManager.Instance.GetInactiveColor();
        colorType = ColorManager.Instance.GetInactiveColor();
        GetComponent<Renderer>().sharedMaterial = ColorManager.Instance.materials.Find(material => material.colorType == InGameColorType.Grey).material;
    }

    public void MakeBiggerWithLerp(Vector3 targetScale)
    {
        this.targetScale = targetScale;

        if (moveTween != null && moveTween.IsActive())
        {
            moveTween.Kill();
        }

        moveTween = _transform.DOLocalMove(localMovePoint, .35f)
            .SetLoops(-1, LoopType.Yoyo);
    }

    public void ResetScale()
    {
        targetScale = initScale;
        _transform.localPosition = initPosition;
        moveTween.Kill();
        moveTween = null;
    }
}

public enum PlatformLocateType
{
    Top,
    Bottom,
    Left,
    Right
}
