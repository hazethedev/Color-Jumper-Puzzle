using System.Collections;
using System.Collections.Generic;

using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : Singleton<UIManager>
{
    [Header("Start Screen")]
    [SerializeField] private RectTransform startScreen;
    [SerializeField] private TextMeshProUGUI startScreen_LevelText;
    [SerializeField] private TextMeshProUGUI startScreen_MoneyText;
    [SerializeField] private Transform tapToStartImage;


    [Space(5)]

    [Header("In-Game Screen")]
    [SerializeField] private RectTransform inGameScreen;
    [SerializeField] private TextMeshProUGUI inGameScreen_MoneyText;
    [SerializeField] private TextMeshProUGUI inGameScreen_LevelText;

    [Space(5)]

    [Header("Win Screen")]
    [SerializeField] private RectTransform winScreen;
    [SerializeField] private RectTransform winScreen_MoneyBG;
    [SerializeField] private TextMeshProUGUI winScreen_MoneyText;
    [SerializeField] private Image winScreen_LevelEndMoneyImage;
    [SerializeField] private TextMeshProUGUI winScreen_LevelEndMoneyText;
    [SerializeField] private RectTransform winScreen_moneyImageRef;
    [SerializeField] private RectTransform winScreen_LightImage;
    [SerializeField] private RectTransform[] winScreen_moneyAnimImageRefPoints;
    [SerializeField] private RectTransform moneyAnimDestinationRefPoint;

    [Space(5)]

    [Header("Lose Screen")]
    [SerializeField] private RectTransform loseScreen;
    [SerializeField] private RectTransform loseScreen_LightImage;

    [Header("Stars")]
    [SerializeField] private RectTransform starPositionsRefPoint;
    [SerializeField] float starSlotBorder = 100f;
    List<Image> starSlotImages;

    [Space(5)]

    [Header("Buttons")]
    [SerializeField] private Button nextButton;
    [SerializeField] private Button retryButton;
    [SerializeField] private Button inGameRetryButton;

    [Space(5)]

    [Header("Target Indicators")]
    [SerializeField] private RectTransform targetIndicatorsParent;
    //public List<TargetIndicator> targetIndicators = new List<TargetIndicator>();

    [Space(5)]

    [Header("Incrementals")]
    [Header("IncrementalExample")]
    [SerializeField] private GameObject incomeIncrementEnable;
    [SerializeField] private TextMeshProUGUI incomeIncrementEnable_LevelText;
    [SerializeField] private TextMeshProUGUI incomeIncrementEnable_MoneyText;

    [SerializeField] private GameObject incomeIncrementDisable;
    [SerializeField] private TextMeshProUGUI incomeIncrementDisable_LevelText;
    [SerializeField] private TextMeshProUGUI incomeIncrementDisable_MoneyText;

    [Space(5)]

    [SerializeField] private Transform[] moneyImageAnimRefs;

    [Header("Event Channels")]
    [SerializeField] private InGameEventChannel inGameEventChannel;

    protected override void Awake()
    {
        base.Awake();

        inGameEventChannel.GameStartedEvent += OnGameStarted;
        inGameEventChannel.LevelStartedEvent += OnLevelStarted;
        inGameEventChannel.LevelAccomplishedEvent += OnLevelAccomplished;
        inGameEventChannel.LevelFailedEvent += OnLevelFailed;
        inGameEventChannel.MoneyUpdatedEvent += OnMoneyUpdated;
    }

    void OnDestroy()
    {
        inGameEventChannel.GameStartedEvent -= OnGameStarted;
        inGameEventChannel.LevelStartedEvent -= OnLevelStarted;
        inGameEventChannel.LevelAccomplishedEvent -= OnLevelAccomplished;
        inGameEventChannel.LevelFailedEvent -= OnLevelFailed;
        inGameEventChannel.MoneyUpdatedEvent -= OnMoneyUpdated;
    }

    Tween tapToStartTween;
    void Start()
    {
        System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-US");
        DOTween.useSafeMode = false;
        tapToStartImage.transform.DORewind();
        tapToStartTween = tapToStartImage.transform.DOPunchScale(Vector3.one * .2f, 2f, elasticity: 0, vibrato: 1)
            .SetEase(Ease.Linear)
            .SetLoops(-1);

        starSlotImages = new List<Image>();
        HandleStarSlots();
    }

    void Update()
    {
        //UpdateTargetIndicators();
    }

    private void OnGameStarted()
    {
        //ElephantSDK.Elephant.LevelStarted(currentLevel);
        startScreen_MoneyText.text = GameManager.Instance.currentMoney.ToString();
        startScreen_LevelText.text = "Level " + GameManager.Instance.level.ToString();

        HandleIncrementals();
    }

    private void OnLevelStarted()
    {
        inGameScreen_MoneyText.text = Mathf.RoundToInt(GameManager.Instance.currentMoney).ToString();
        inGameScreen_LevelText.text = "Level " + GameManager.Instance.level.ToString();

        startScreen.gameObject.SetActive(false);
        inGameScreen.gameObject.SetActive(true);
        BringStarSlotsWithAnim();
    }

    void OnLevelAccomplished()
    {
        winScreen_MoneyText.text = GameManager.Instance.currentMoney.ToString();
        winScreen_LevelEndMoneyText.text = Mathf.RoundToInt(GameManager.Instance.moneyEarnedInLevel * .5f) + " x " + GameManager.Instance.multiplier;
        //winScreen_LightImage.DORotate(new Vector3(0, 0, 360), 10f, RotateMode.FastBeyond360)
        //    .SetLoops(-1)
        //    .SetEase(Ease.Linear);

        inGameScreen.gameObject.SetActive(false);
        winScreen.gameObject.SetActive(true);

        //float firstPartDuration = .5f;
        //float secondPartDuration = .75f;
        //int index = 0;
        //float timePosition = 0f;
        //Sequence sequence = DOTween.Sequence();

        //foreach (RectTransform moneyRefPoint in winScreen_moneyAnimImageRefPoints)
        //{
        //    GameObject moneyImageGO = ObjectPooler.Instance.SpawnFromPool("moneyUI", winScreen_LevelEndMoneyImage.rectTransform.position, Quaternion.identity, false);
        //    RectTransform moneyImageTransform = moneyImageGO.GetComponent<RectTransform>();

        //    moneyImageTransform.localScale = Vector3.one * .512f;

        //    Tween moneyFirstMoveTween = moneyImageTransform.DOMove(moneyRefPoint.position, firstPartDuration);
        //    Tween moneyFirstScaleTween = moneyImageTransform.DOScale(Vector3.one, firstPartDuration).OnStart(() => moneyImageGO.SetActive(true));
        //    Tween moneySecondMoveTween = moneyImageTransform.DOMove(moneyAnimDestinationRefPoint.position, secondPartDuration).SetEase(Ease.InExpo);
        //    Tween moneySecondScaleTween = moneyImageTransform.DOScale(Vector3.one * .9f, secondPartDuration)
        //        .OnComplete(() =>
        //        {
        //            // Taptic.Light();
        //            ObjectPooler.Instance.PushToQueue("moneyUI", moneyImageGO);
        //            winScreen_MoneyBG.DORewind();
        //            winScreen_MoneyBG.DOPunchScale(Vector3.one * .25f, .25f, 1, .1f);
        //        });

        //    timePosition = firstPartDuration * ((float)index++ / winScreen_moneyAnimImageRefPoints.Length);

        //    sequence.Insert(timePosition, moneyFirstMoveTween).Insert(timePosition, moneyFirstScaleTween)
        //        .Insert(timePosition + 1f, moneySecondMoveTween).Insert(timePosition + 1f, moneySecondScaleTween);
        //}
    }

    IEnumerator ShowNextButton()
    {
        yield return Utils.GetWaitForSeconds(1f);
        nextButton.gameObject.SetActive(true);
    }

    void OnLevelFailed()
    {
        //loseScreen_LightImage.DORotate(new Vector3(0, 0, 360), 10f, RotateMode.FastBeyond360)
        //    .SetLoops(-1)
        //    .SetEase(Ease.Linear);

        inGameScreen.gameObject.SetActive(false);
        loseScreen.gameObject.SetActive(true);
    }

    Tween moneyDecreaseTween;
    void OnMoneyUpdated(int updatedAmount)
    {
        if (updatedAmount > 0)
        {
            GameObject moneyTextGO = ObjectPooler.Instance.SpawnFromPool("moneyText", Vector3.zero, Quaternion.identity, false);
            moneyTextGO.transform.localScale = Vector3.one;

            TextMeshProUGUI moneyTextMesh = moneyTextGO.GetComponent<TextMeshProUGUI>();
            moneyTextMesh.text = "+" + updatedAmount;

            RectTransform rectTransform = moneyTextGO.GetComponent<RectTransform>();
            rectTransform.anchoredPosition = new Vector2(783.9f, 1530.601f);
            rectTransform.DOAnchorPosY(1593.3f, .25f)
                .OnStart(() => 
                {
                    moneyTextGO.SetActive(true);
                    inGameScreen_MoneyText.text = GameManager.Instance.currentMoney.ToString();
                    winScreen_MoneyText.text = GameManager.Instance.currentMoney.ToString();
                })
                .OnComplete(() =>
                {
                    ObjectPooler.Instance.PushToQueue("moneyText", moneyTextGO, false);
                });
        }
        else
        {
            if (moneyDecreaseTween != null && moneyDecreaseTween.IsActive())
            {
                moneyDecreaseTween.Kill();
            }

            moneyDecreaseTween = DOVirtual.Int(int.Parse(inGameScreen_MoneyText.text), GameManager.Instance.currentMoney, .5f, intValue =>
            {
                inGameScreen_MoneyText.text = intValue.ToString();
                startScreen_MoneyText.text = intValue.ToString();
            }).OnComplete(() => 
            {
                moneyDecreaseTween = null;
            });
        }
    }

    public void IndicateFinishPlatform()
    {
        FinishPlatformController finish = GameManager.Instance.finishController;
        UILineController.Instance.SetupLine(PlayerController.Instance.RayStartPoint.position, finish.indicatorRefPoint.position);
        UILineController.Instance.SetColor(ColorManager.Instance.GetMaterial(finish.colorType).material.color);
    }

    public void DeIndicateFinishPlatform()
    {
        UILineController.Instance.Clear();
    }

    List<RectTransform> currentIndicatorRects = new List<RectTransform>();
    Sequence indicatorSequence;
    public void IndicateSubPlatform(SubPlatformController subPlatform)
    {
        UILineController.Instance.SetupLine(PlayerController.Instance.RayStartPoint.position, subPlatform.surfacePoint.position);
        UILineController.Instance.SetColor(ColorManager.Instance.GetMaterial(subPlatform.colorType).material.color);

        //if (indicatorSequence != null && indicatorSequence.IsActive())
        //{
        //    indicatorSequence.Kill();
        //}

        //float sequenceDuration = 1f;
        //int index = 0;
        //float timePosition = 0f;
        //float startAlpha = .59f;
        //float endAlpha = 0f;
        //indicatorSequence = DOTween.Sequence();

        //for (int i = 0; i < 3; i++)
        //{
        //    GameObject indicatorGO = ObjectPooler.Instance.SpawnFromPool("triangleIndicator", Vector3.zero, Quaternion.identity, false);
        //    RectTransform indicatorRect = indicatorGO.GetComponent<RectTransform>();
        //    Image indicatorImage = indicatorRect.GetChild(0).GetComponent<Image>();
        //    Vector3 platformScreenPosition = CameraController.Instance.cam.WorldToScreenPoint(subPlatform.transform.position);
        //    indicatorRect.position = platformScreenPosition;

        //    Vector3 rot = indicatorRect.localRotation.eulerAngles;
        //    switch (subPlatform.locateType)
        //    {
        //        case PlatformLocateType.Bottom:
        //            rot.z = -135f;
        //            break;
        //        case PlatformLocateType.Top:
        //            rot.z = 45f;
        //            break;
        //        case PlatformLocateType.Left:
        //            rot.z = 135f;
        //            break;
        //        case PlatformLocateType.Right:
        //            rot.z = -45f;
        //            break;
        //    }
        //    indicatorRect.localRotation = Quaternion.Euler(rot);

        //    Tween fadeTween = DOVirtual.Float(startAlpha, endAlpha, sequenceDuration, value =>
        //    {
        //        Color color = indicatorImage.color;
        //        color.a = value;
        //        indicatorImage.color = color;
        //    });

        //    Tween scaleTween = indicatorRect.DOScale(Vector3.one * 1.5f, sequenceDuration);

        //    currentIndicatorRects.Add(indicatorRect);
        //    indicatorGO.SetActive(true);
        //    timePosition = sequenceDuration * ((float)index++ / 3);

        //    indicatorSequence.Insert(timePosition, fadeTween).Insert(timePosition, scaleTween);
        //}

        //indicatorSequence
        //    .OnStart(() =>
        //    {
        //        UILineController.Instance.SetupLine(PlayerController.Instance.RayStartPoint.position, subPlatform.surfacePoint.position);
        //    })
        //    .OnComplete(() =>
        //    {
        //        currentIndicatorRects.ForEach(indicator =>
        //        {
        //            Image indicatorImage = indicator.GetChild(0).GetComponent<Image>();
        //            Color color = indicatorImage.color;
        //            color.a = startAlpha;
        //            indicatorImage.color = color;

        //            indicator.localScale = Vector3.one;

        //            ObjectPooler.Instance.PushToQueue("triangleIndicator", indicator.gameObject, false);
        //        });
        //    });
    }

    public void DeIndicateSubPlatform()
    {
        UILineController.Instance.Clear();

        if (currentIndicatorRects.Count != 0)
        {
            indicatorSequence.Kill();
            UILineController.Instance.Clear();
            currentIndicatorRects.ForEach(indicator =>
            {
                Image indicatorImage = indicator.GetChild(0).GetComponent<Image>();
                Color color = indicatorImage.color;
                color.a = .59f;
                indicatorImage.color = color;

                indicator.localScale = Vector3.one;

                ObjectPooler.Instance.PushToQueue("triangleIndicator", indicator.gameObject, false);
            });
        }
    }

    public void PlayStarAnim(Vector3 worldPosition)
    {
        GameObject starImageGO = ObjectPooler.Instance.SpawnFromPool("starImage", Vector3.zero, Quaternion.identity, false);
        Image starImage = starImageGO.GetComponent<Image>();
        Transform starImageTransform = starImageGO.transform;

        //Vector3 starInitScale = starImageTransform.localScale;
        Vector3 starScreenPosition = CameraController.Instance.cam.WorldToScreenPoint(worldPosition);
        starImageTransform.position = starScreenPosition;
        starImageTransform.localScale = Vector3.zero;

        Image slotImage = starSlotImages.Find(starSlotImage => starSlotImage.transform.childCount == 0);
        Transform slotImageTransform = slotImage.transform;
        starImageTransform.SetParent(slotImage.transform, true);

        float moveBackDuration = .25f;
        float moveToSlotDuration = .75f;
        Sequence sequence = DOTween.Sequence();

        Tween starScaleTween = starImageTransform.DOBlendableScaleBy(Vector3.one * .9f, .25f);
        Tween starRotationTween = starImageTransform.DOLocalRotate(new Vector3(0f, 0f, -360f * 7f), moveBackDuration + moveToSlotDuration, RotateMode.LocalAxisAdd);

        // moveback
        Vector3 slotDirection = (slotImageTransform.position - starImageTransform.position).normalized;
        slotDirection = slotImageTransform.InverseTransformDirection(slotDirection);

        Tween starMovebackTween = starImageTransform.DOLocalMove(starImageTransform.localPosition - (1500f * slotDirection), moveBackDuration).SetEase(Ease.OutBack, -2f, 100f);

        // move to its slot
        Tween tapticTween = DOVirtual.Int(0, 20, moveToSlotDuration, value => Taptic.Light());
        Tween starMoveTween = starImageTransform.DOLocalMove(Vector3.zero, moveToSlotDuration).SetEase(Ease.InElastic, 3f, 50f)
            .OnComplete(() =>
            {
                GameObject starPoofParticleGO = ObjectPooler.Instance.SpawnFromPool("starPoof", Vector3.zero, Quaternion.Euler(-90f, 0f, 0f), false);
                ParticleSystem starPoofParticle = starPoofParticleGO.GetComponent<ParticleSystem>();
                Transform starPoofTransform = starPoofParticleGO.transform;

                Vector3 starEndPosition = CameraController.Instance.cam.ScreenToWorldPoint(starImageTransform.position);
                starPoofTransform.position = starEndPosition;
                starPoofParticleGO.SetActive(true); 
                starPoofParticle.Play();
                starImageTransform.GetChild(0).gameObject.SetActive(false);
                StartCoroutine(Utils.PushObjectToPool("starPoof", starPoofParticleGO, 1f));
            });
        Tween slotScaleTween = slotImageTransform.DOPunchScale(Vector3.one * .05f, .5f);

        sequence
            .Insert(0f, starScaleTween)
            .Insert(0f, starMovebackTween)
            .Insert(0f, starRotationTween)
            .Insert(moveBackDuration, tapticTween)
            .Insert(moveBackDuration, starMoveTween)
            .Insert(moveBackDuration + moveToSlotDuration, slotScaleTween)
            .OnStart(() => starImage.gameObject.SetActive(true));
    }

    void HandleStarSlots()
    {
        int starCount = GameManager.Instance.keyCountToWin;

        float positionX = starCount % 2 == 0 ? starSlotBorder * .5f : 0f;
        positionX -= Mathf.FloorToInt(starCount * .5f) * starSlotBorder;

        //List<Vector2> starSlotPositions = new List<Vector2>();

        for (int i = 0; i < starCount; i++)
        {
            GameObject starSlotImageGO = ObjectPooler.Instance.SpawnFromPool("starSlotImage", Vector3.zero, Quaternion.identity, false);
            Image starSlotImage = starSlotImageGO.GetComponent<Image>();

            Vector3 pos = starSlotImage.transform.localPosition;
            pos.x = positionX;
            pos.y = 0f;
            starSlotImage.transform.localPosition = pos;
            positionX += starSlotBorder;

            //starSlotPositions.Add(pos);

            starSlotImages.Add(starSlotImage);
            //starSlotImage.gameObject.SetActive(true);
        }
    }

    void BringStarSlotsWithAnim()
    {
        List<Vector2> starSlotPositions = starSlotImages.ConvertAll(starSlotImage => (Vector2)starSlotImage.transform.localPosition);

        float duration = .75f;
        Sequence sequence = DOTween.Sequence();

        for (int i = 0; i < starSlotImages.Count; i++)
        {
            Image starSlotImage = starSlotImages[i];
            Vector2 starSlotImagePos = starSlotPositions[i];

            GameObject starSlotImageGOClone1 = ObjectPooler.Instance.SpawnFromPool("starSlotImage", Vector3.zero, Quaternion.identity, false);
            Image starSlotImageClone1 = starSlotImageGOClone1.GetComponent<Image>();
            Vector3 clone1Pos = starSlotImageClone1.transform.localPosition;
            clone1Pos.x = -1000f;
            clone1Pos.y = 0f;
            starSlotImageClone1.transform.localPosition = clone1Pos;

            GameObject starSlotImageGOClone2 = ObjectPooler.Instance.SpawnFromPool("starSlotImage", Vector3.zero, Quaternion.identity, false);
            Image starSlotImageClone2 = starSlotImageGOClone2.GetComponent<Image>();
            Vector3 clone2Pos = starSlotImageClone2.transform.localPosition;
            clone2Pos.x = 1000f;
            clone2Pos.y = 0f;
            starSlotImageClone2.transform.localPosition = clone2Pos;

            Tween clone1MoveTween = starSlotImageClone1.transform.DOLocalMove(starSlotImagePos, duration)
                .SetEase(Ease.InOutBack, 2)
                .OnStart(() => starSlotImageGOClone1.SetActive(true));
            Tween clone2MoveTween = starSlotImageClone2.transform.DOLocalMove(starSlotImagePos, duration)
                .SetEase(Ease.InOutBack, 2)
                .OnStart(() => starSlotImageGOClone2.SetActive(true))
                .OnComplete(() => starSlotImage.gameObject.SetActive(true));


            sequence.Insert(i * duration, clone1MoveTween).Insert(i * duration, clone2MoveTween);
        }
    }


    #region TargetIndicators

    //public TargetIndicator AddTargetIndicator(GameObject target, Color color, Sprite inScreenImage, Sprite offScreenImage)
    //{
    //    Canvas canvas = GetComponent<Canvas>();
    //    //TargetIndicator indicator = Instantiate(targetIndicatorPrefab, canvas.transform);
    //    TargetIndicator indicator = ObjectPooler.Instance.SpawnFromPool("targetIndicator", transform.position, Quaternion.identity, false).GetComponent<TargetIndicator>();
    //    indicator.InitialiseTargetIndicator(target, CameraController.Instance.cam, canvas);
    //    indicator.SetImageAndColors(color, inScreenImage, offScreenImage);
    //    indicator.transform.SetParent(targetIndicatorsParent, false);
    //    indicator.rectTransform.localScale = Vector3.one * .45f;
    //    targetIndicators.Add(indicator);

    //    indicator.gameObject.SetActive(true);

    //    return indicator;
    //}

    //void UpdateTargetIndicators()
    //{
    //    if (targetIndicators.Count > 0)
    //    {
    //        targetIndicators.ForEach(targetIndicator => targetIndicator.UpdateTargetIndicator());
    //    }
    //}

    //public void ChangeIndicatorTarget(TargetIndicator indicator, GameObject target)
    //{
    //    indicator.InitialiseTargetIndicator(target, CameraController.Instance.cam, GetComponent<Canvas>());
    //}

    //public void RemoveTargetIndicator(TargetIndicator indicator)
    //{
    //    indicator.gameObject.SetActive(false);
    //    targetIndicators.Remove(indicator);

    //    ObjectPooler.Instance.PushToQueue("targetIndicator", indicator.gameObject, false);
    //}

    #endregion

    #region Button Clicks

    public void TapToStartButtonClick()
    {
        Taptic.Light();

        startScreen.gameObject.SetActive(false);
        inGameScreen.gameObject.SetActive(true);

        GameManager.Instance.StartLevel();

        tapToStartTween.Kill();
    }

    public void RetryButtonClick()
    {
        Taptic.Light();
        retryButton.interactable = false;
        GameManager.Instance.RestartLevel();
    }

    public void NextLevelButtonClick()
    {
        Taptic.Light();
        nextButton.interactable = false;
        GameManager.Instance.NextLevel();
    }

    public void RefreshButtonClick()
    {
        Taptic.Light();
        inGameRetryButton.interactable = false;
        GameManager.Instance.RestartLevel();
    }

    #endregion

    #region Incrementals

    private void HandleIncrementals()
    {
        //int currentGem = GameManager.Instance.currentGem;
        //Settings settings = GameManager.Instance.settings;

        //// income
        //int incomeLevel = GameManager.Instance.incomeLevel;
        //int incomeUpgradePrice = settings.GetIncomeUpgradePrice(incomeLevel);

        //if (incomeUpgradePrice <= currentGem)
        //{
        //    incomeIncrementDisable.SetActive(false);
        //    incomeIncrementEnable.SetActive(true);

        //    incomeIncrementEnable_LevelText.text = "LVL " + (incomeLevel);
        //    incomeIncrementEnable_MoneyText.text = incomeUpgradePrice.ToString();
        //}
        //else
        //{
        //    incomeIncrementEnable.SetActive(false);
        //    incomeIncrementDisable.SetActive(true);

        //    incomeIncrementDisable_LevelText.text = "LVL " + (incomeLevel);
        //    incomeIncrementDisable_MoneyText.text = incomeUpgradePrice.ToString();
        //}
    }

    public void IncomeIncrementalButtonClick()
    {
        //int currentGem = GameManager.Instance.currentGem;
        //Settings settings = GameManager.Instance.settings;

        //// income
        //int incomeLevel = GameManager.Instance.incomeLevel;
        //int incomeUpgradePrice = settings.GetIncomeUpgradePrice(incomeLevel);
        //int nextUpgradePrice = settings.GetIncomeUpgradePrice(incomeLevel + 1);

        //CheckSpawnLevelIncremental(currentGem - incomeUpgradePrice);

        //if (currentGem - incomeUpgradePrice >= nextUpgradePrice)
        //{
        //    incomeIncrementDisable.SetActive(false);
        //    incomeIncrementEnable.SetActive(true);

        //    incomeIncrementEnable_LevelText.text = "LVL " + (incomeLevel + 1);
        //    incomeIncrementEnable_MoneyText.text = nextUpgradePrice.ToString();
        //}
        //else
        //{
        //    incomeIncrementEnable.SetActive(false);
        //    incomeIncrementDisable.SetActive(true);

        //    incomeIncrementDisable_LevelText.text = "LVL " + (incomeLevel + 1);
        //    incomeIncrementDisable_MoneyText.text = nextUpgradePrice.ToString();
        //}

        //GameManager.Instance.UpdateGem(-incomeUpgradePrice);
        //GameManager.Instance.UpgradeIncomeLevel();
    }

    void CheckSpawnLevelIncremental(int moneyToCheckFor)
    {
        //Settings settings = GameManager.Instance.settings;
        //int spawnLevel = GameManager.Instance.spawnLevelLevel;
        //int spawnLevelUpgradePrice = settings.GetSpawnUpgradePrice(spawnLevel);

        //if (moneyToCheckFor >= spawnLevelUpgradePrice)
        //{
        //    spawnLevelIncrementDisable.SetActive(false);
        //    spawnLevelIncrementEnable.SetActive(true);

        //    spawnLevelIncrementEnable_LevelText.text = "LVL " + (spawnLevel);
        //    spawnLevelIncrementEnable_MoneyText.text = spawnLevelUpgradePrice.ToString();
        //}
        //else
        //{
        //    spawnLevelIncrementEnable.SetActive(false);
        //    spawnLevelIncrementDisable.SetActive(true);

        //    spawnLevelIncrementDisable_LevelText.text = "LVL " + (spawnLevel);
        //    spawnLevelIncrementDisable_MoneyText.text = spawnLevelUpgradePrice.ToString();
        //}
    }

    IEnumerator IncrementalsAnimationCoroutine(params Transform[] boosts)
    {
        yield return new WaitForSeconds(2.0f);

        Sequence sequence = DOTween.Sequence();

        Ease ease = Ease.InOutBounce;
        Vector3 punchScale = Vector3.one * .1f;
        float duration = .5f;
        int vibrato = 1;


        foreach (Transform boost in boosts)
        {
            sequence.Join(boost.DOPunchScale(punchScale, duration, vibrato).SetEase(ease));
        }

        sequence.SetLoops(-1, LoopType.Yoyo);
        sequence.SetDelay(1.5f);
    }

    #endregion
}
