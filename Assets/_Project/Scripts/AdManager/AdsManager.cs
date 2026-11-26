using System;
using System.Collections.Concurrent;
using BlockBlast.UI;
using GoogleMobileAds.Ump.Api;
using Unity.Services.LevelPlay;
using UnityEngine;
using UnityEngine.SceneManagement;

// The existing manager remains the only owner of SDK initialization and native ads.
public class AdsManager : MonoBehaviour
{
    private const int MaxInitializationAttempts = 3;
    private const float LateRewardWindow = 30f;

    public static AdsManager Instance
    {
        get;
        private set;
    }

    [SerializeField]
    private AdsConfiguration configuration;
    // Retained only to preserve serialized values in the old TestQC scene; never used for requests.
    [SerializeField, HideInInspector]
    private string bannerAdUnitId, rewardedAdUnitId, interstitialAdUnitId;
    [SerializeField, HideInInspector]
    private bool loadBannerOnStart, bannerAtTop;
    private readonly ConcurrentQueue<Action> mainThread = new ConcurrentQueue<Action>();
    private LevelPlayBannerAd bannerView;
    private LevelPlayRewardedAd rewardedAd;
    private LevelPlayInterstitialAd interstitialAd;
    private Action interstitialCompletion;
    private bool interstitialLoading;
    private float interstitialRetryAt, interstitialDeadline;
    private int interstitialFailures;
    private RewardedRequest activeRequest;
    private RewardedRequest closedRequest;
    private LevelPlayRewardedAd closedRewardedAd;
    private float closedRewardDeadline;
    private bool alive, consentPending, consentReady, initializeStarted, isInitialized;
    private bool bannerLoaded, bannerLoading, rewardLoading, showing, menuLeaving, privacyShowing;
    private int bannerGeneration, rewardGeneration, bannerFailures, rewardFailures, consentGeneration;
    private float bannerRetryAt, rewardRetryAt, consentRetryAt, bannerDeadline, rewardDeadline, rewardLoadedAt;
    private int bannerWidth, bannerScreenHeight;
    private bool networkWasAvailable;
    private float consentDeadline, initializationDeadline, initializationRetryAt, displayDeadline;

    public void LogDiagnostic(string message)
    {
        if (Application.isEditor || Debug.isDebugBuild || (configuration != null && configuration.enableDiagnostics))
        {
            Debug.Log("[AdsManager] " + message, this);
        }
    }

#if UNITY_EDITOR
    // Used only by deterministic Editor regression checks; never included in a player build.
    internal static bool? NetworkOverrideForTests;

#endif
    public static bool NetworkAvailable
    {
        get
        {
#if UNITY_EDITOR
            if (NetworkOverrideForTests.HasValue)
            {
                return NetworkOverrideForTests.Value;
            }

#endif
            return Application.internetReachability != NetworkReachability.NotReachable;
        }
    }

    public string RewardedStatus =>
        !NetworkAvailable ?
        "Bạn cần kết nối Internet để xem quảng cáo." :
        !isInitialized ?
        Status :
        rewardLoading ? "Quảng cáo đang được tải, vui lòng thử lại sau." : "Quảng cáo chưa sẵn sàng. Vui lòng thử lại sau.";

    public bool IsInitialized => isInitialized;

    public bool IsShowing => showing;

    public bool IsRewardedReady =>
        NetworkAvailable && isInitialized && consentReady && !privacyShowing && !showing && rewardedAd != null &&
        rewardedAd.IsAdReady();

    public bool BannerVisible
    {
        get;
        private set;
    }

    public bool PrivacyOptionsRequired =>
        PlatformAllowsAds && ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required;

    public int InitializationCalls
    {
        get;
        private set;
    }

    public int BannerCreations
    {
        get;
        private set;
    }

    public string Status
    {
        get;
        private set;
    } = "Chưa khởi tạo";

    private bool MenuAllowed =>
        configuration != null && !menuLeaving && !privacyShowing && !showing &&
        SceneManager.GetActiveScene().name == configuration.mainMenuScene;

    private bool PlatformAllowsAds
    {
        get
        {
            if (configuration == null)
            {
                return false;
            }

#if UNITY_EDITOR
            return configuration.simulateLevelPlayInEditor;
#elif UNITY_ANDROID && DEVELOPMENT_BUILD
            return configuration.allowAndroidDevelopmentAdRequests && configuration.levelPlayPrivacyIntegrationReady;
#elif UNITY_ANDROID
            return configuration.levelPlayPrivacyIntegrationReady;
#else
            return false;
#endif
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap() => EnsureInstance();

    public static AdsManager EnsureInstance()
    {
        if (Instance != null)
        {
            return Instance;
        }

        var existing = FindFirstObjectByType<AdsManager>();
        return existing != null ? existing : new GameObject("AdsManager").AddComponent<AdsManager>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        alive = true;
        networkWasAvailable = NetworkAvailable;
        DontDestroyOnLoad(gameObject);
        if (configuration == null)
        {
            configuration = Resources.Load<AdsConfiguration>("AdsConfiguration");
        }

        SceneManager.activeSceneChanged += SceneChanged;
        LogDiagnostic("Configuration loaded=" + (configuration != null) + "; development=" + Debug.isDebugBuild +
            "; privacyGate=" + (configuration != null && configuration.levelPlayPrivacyIntegrationReady) +
            "; platformAllowed=" + PlatformAllowsAds + "; network=" + NetworkAvailable);
    }

    private void Start()
    {
        if (Instance == this)
        {
            InitializeAds();
        }
    }

    private void Post(Action action)
    {
        mainThread.Enqueue(action);
    }

    private void Update()
    {
        if (!alive)
        {
            return;
        }

        // Drain a snapshot so synchronous SDK clients cannot cause a recursive load loop.
        int count = mainThread.Count;
        for (int i = 0; i < count && mainThread.TryDequeue(out var action); i++)
        {
            try
            {
                action();
            }
            catch (Exception e)
            {
                Debug.LogException(e, this);
            }
        }

        if (closedRequest != null && Time.unscaledTime >= closedRewardDeadline && Application.isFocused)
        {
            CompleteClosedReward(false);
        }

        if (configuration == null)
        {
            return;
        }

        if (showing && Time.unscaledTime > displayDeadline && Application.isFocused)
        {
            if (activeRequest != null)
            {
                FinishDisplay(rewardedAd, activeRequest, true);
            }
            else
            {
                FinishInterstitial(true);
            }
        }

        bool online = NetworkAvailable;
        if (!online)
        {
            if (networkWasAvailable)
            {
                DestroyBanner();
                if (!showing)
                {
                    DestroyRewarded();
                    DestroyInterstitial();
                }

                if (consentPending)
                {
                    consentGeneration++;
                    consentPending = false;
                }
            }

            networkWasAvailable = false;
            return;
        }

        if (!networkWasAvailable)
        {
            networkWasAvailable = true;
            consentRetryAt = bannerRetryAt = rewardRetryAt = interstitialRetryAt = 0;
        }

        if (consentPending && Time.unscaledTime > consentDeadline)
        {
            consentGeneration++;
            consentPending = false;
            consentRetryAt = Time.unscaledTime + 30;
        }

        if (initializeStarted && !isInitialized && Time.unscaledTime > initializationDeadline)
        {
            // The SDK has not confirmed failure. Do not send another init while one is outstanding.
            Status = "LevelPlay initialization timed out; waiting for SDK callback.";
            LogDiagnostic(Status);
            initializationDeadline = float.PositiveInfinity;
        }

        if (!consentReady && !consentPending && !privacyShowing && Time.unscaledTime >= consentRetryAt)
        {
            InitializeAds();
        }

        if (consentReady && !isInitialized && !initializeStarted && !privacyShowing && Time.unscaledTime >= initializationRetryAt)
        {
            InitializeSdk();
        }

        if (!isInitialized || !consentReady || privacyShowing)
        {
            return;
        }

        if (!MenuAllowed)
        {
            if (bannerView != null && (bannerLoading || Application.isEditor))
            {
                DestroyBanner();
            }
            else if (BannerVisible)
            {
                HideBanner();
            }
        }
        else
        {
            if (bannerView != null && (bannerWidth != Screen.width || bannerScreenHeight != Screen.height))
            {
                DestroyBanner();
            }

            if (bannerLoading && Time.unscaledTime > bannerDeadline)
            {
                RetryBanner("load timed out");
            }

            if (bannerView == null && Time.unscaledTime >= bannerRetryAt)
            {
                LoadBanner();
            }
            else if (bannerLoaded && !BannerVisible)
            {
                ShowBanner();
            }
        }

        if (rewardLoading && Time.unscaledTime > rewardDeadline)
        {
            DestroyRewarded();
            rewardRetryAt = Time.unscaledTime + RetryDelay(++rewardFailures);
        }

        if (!showing && rewardedAd != null && Time.unscaledTime - rewardLoadedAt > 3300)
        {
            DestroyRewarded();
        }

        if (!showing && !rewardLoading && rewardedAd == null && Time.unscaledTime >= rewardRetryAt)
        {
            LoadRewarded();
        }

        if (interstitialLoading && Time.unscaledTime >= interstitialDeadline)
        {
            RetryInterstitial();
        }

        if (!showing && interstitialAd == null && Time.unscaledTime >= interstitialRetryAt)
        {
            LoadInterstitial();
        }
    }

    private static float RetryDelay(int attempts) => Mathf.Min(60, 2 * Mathf.Pow(2, Mathf.Min(attempts, 5)));

    public void InitializeAds()
    {
        if (!NetworkAvailable || configuration == null || consentPending || consentReady || privacyShowing ||
            Time.unscaledTime < consentRetryAt)
        {
            return;
        }

        if (!AdsConfiguration.IsLevelPlayIdentifier(configuration.androidLevelPlayAppKey))
        {
            Status = "Cần cấu hình Android App Key từ LevelPlay.";
            LogDiagnostic("Init blocked: invalid or missing LevelPlay app key.");
            consentRetryAt = Time.unscaledTime + 30;
            return;
        }
        if (!PlatformAllowsAds)
        {
#if UNITY_EDITOR
            Status = "Đã tắt quảng cáo mô phỏng trong Unity Editor.";
#elif UNITY_ANDROID && DEVELOPMENT_BUILD
            Status = "Quảng cáo Development bị khóa: cần cấu hình thiết bị test và quyền riêng tư.";
#else
            Status = "Quảng cáo chưa được bật: cần xác minh cấu hình quyền riêng tư LevelPlay.";
#endif
            LogDiagnostic("Init blocked: " + Status);
            consentRetryAt = Time.unscaledTime + 30;
            return;
        }

#if UNITY_EDITOR
        consentReady = true;
        InitializeSdk();
#else
        consentPending = true;
        consentDeadline = Time.unscaledTime + 60;
        int generation = ++consentGeneration;
        Status = "Đang kiểm tra quyền riêng tư";
        LogDiagnostic("UMP update started; child-directed and under-age protections enabled.");
        // Audience confirmed by the owner: ages 6+, worldwide. Apply child protections to all users.
        try
        {
            LevelPlayPrivacySettings.SetCOPPA(true);
            LevelPlayPrivacySettings.SetGDPRConsent(false);
            LevelPlayPrivacySettings.SetCCPA(true);
            LevelPlay.SetMetaData("is_deviceid_optout", "true");
            LevelPlay.SetMetaData("Google_Family_Self_Certified_SDKS", "true");
            LevelPlay.SetMetaData("AdMob_TFCD", "true");
            LevelPlay.SetMetaData("AdMob_TFUA", "true");
            LevelPlay.SetMetaData("AdMob_MaxContentRating", "MAX_AD_CONTENT_RATING_G");
            ConsentInformation.Update(new ConsentRequestParameters { TagForUnderAgeOfConsent = true }, error => Post(() =>
            {
                if (!alive || generation != consentGeneration)
                {
                    return;
                }

                if (error != null)
                {
                    FinishConsent(error);
                    return;
                }

                ConsentForm.LoadAndShowConsentFormIfRequired(formError => Post(() =>
                {
                    if (alive && generation == consentGeneration)
                    {
                        FinishConsent(formError);
                    }
                }));
            }));
        }
        catch (Exception e)
        {
            consentPending = false;
            consentRetryAt = Time.unscaledTime + 30;
            Status = "Không thể kiểm tra quyền riêng tư";
            Debug.LogWarning(e.Message, this);
        }
#endif
    }

    private void FinishConsent(FormError error)
    {
        consentPending = false;
        consentReady = ConsentInformation.CanRequestAds();
        LogDiagnostic("UMP finished; canRequestAds=" + consentReady + "; status=" + ConsentInformation.ConsentStatus +
            "; error=" + (error == null ? "none" : error.ErrorCode.ToString()));
        if (error != null)
        {
            Debug.LogWarning("[AdsManager] Consent: " + error.Message, this);
        }

        if (!consentReady)
        {
            consentRetryAt = Time.unscaledTime + 30;
            Status = "Chưa đủ điều kiện yêu cầu quảng cáo";
            return;
        }

        InitializeSdk();
    }

    private void InitializeSdk()
    {
        if (!NetworkAvailable || !PlatformAllowsAds || !consentReady || initializeStarted || isInitialized ||
            InitializationCalls >= MaxInitializationAttempts || Time.unscaledTime < initializationRetryAt)
        {
            return;
        }

        initializeStarted = true;
        initializationDeadline = Time.unscaledTime + 60;
        if (InitializationCalls == 0)
        {
            LevelPlay.OnInitSuccess += OnLevelPlayInitialized;
            LevelPlay.OnInitFailed += OnLevelPlayInitFailed;
        }
        InitializationCalls++;
        Status = "Đang khởi tạo quảng cáo";
        LogDiagnostic("LevelPlay init attempt=" + InitializationCalls);
        try
        {
            LevelPlay.Init(configuration.androidLevelPlayAppKey);
        }
        catch (Exception e)
        {
            HandleInitializationFailure(e.Message);
        }
    }

    private void OnLevelPlayInitialized(LevelPlayConfiguration result) => Post(() =>
    {
        if (!alive || !initializeStarted || isInitialized)
        {
            return;
        }

        isInitialized = true;
        initializeStarted = false;
        Status = "LevelPlay initialized";
        LogDiagnostic("LevelPlay init succeeded; preload all formats.");
        LoadRewarded();
        LoadInterstitial();
        if (MenuAllowed)
        {
            LoadBanner();
        }
    });

    private void OnLevelPlayInitFailed(LevelPlayInitError error) =>
        Post(() => HandleInitializationFailure(error.ToString()));

    private void HandleInitializationFailure(string reason)
    {
        if (!alive || !initializeStarted || isInitialized)
        {
            return;
        }

        initializeStarted = false;
        bool retry = InitializationCalls < MaxInitializationAttempts;
        initializationRetryAt = retry ? Time.unscaledTime + RetryDelay(InitializationCalls) : float.PositiveInfinity;
        Status = retry ? "LevelPlay init failed; retry scheduled: " + reason :
            "LevelPlay init failed; retry limit reached: " + reason;
        Debug.LogWarning("[AdsManager] " + Status, this);
    }

    public void ShowPrivacyOptions()
    {
        if (!PrivacyOptionsRequired || showing || privacyShowing || consentPending)
        {
            return;
        }

        privacyShowing = true;
        consentReady = false;
        DestroyBanner();
        DestroyRewarded();
        DestroyInterstitial();
        try
        {
            ConsentForm.ShowPrivacyOptionsForm(error => Post(() =>
            {
                if (!alive)
                {
                    return;
                }

                privacyShowing = false;
                FinishConsent(error);
            }));
        }
        catch (Exception e)
        {
            privacyShowing = false;
            consentRetryAt = Time.unscaledTime + 30;
            Debug.LogWarning(e.Message, this);
        }
    }

    private void SceneChanged(Scene previous, Scene next)
    {
        LogDiagnostic("Scene changed; bannerAllowed=" + (next.name == configuration.mainMenuScene));
        menuLeaving = false;
        activeRequest?.CancelRecipient();
        ClearClosedReward();
        interstitialCompletion = null;
        if (!MenuAllowed)
        {
            if (bannerView != null && (bannerLoading || Application.isEditor))
            {
                DestroyBanner();
            }
            else if (BannerVisible)
            {
                HideBanner();
            }
        }
        else if (isInitialized && consentReady)
        {
            ShowBanner();
        }
    }

    public void LeaveMainMenu()
    {
        menuLeaving = true;
        if (bannerView != null && (bannerLoading || Application.isEditor))
        {
            DestroyBanner();
        }
        else
        {
            HideBanner();
        }
    }

    public void ResumeMainMenu()
    {
        menuLeaving = false;
        ShowBanner();
    }

    public void LoadBanner()
    {
        if (!NetworkAvailable || !isInitialized || !consentReady || !MenuAllowed || bannerView != null || bannerLoading ||
            Time.unscaledTime < bannerRetryAt)
        {
            return;
        }

        if (!AdsConfiguration.IsLevelPlayIdentifier(configuration.levelPlayBannerAdUnitId))
        {
            return;
        }

        bannerWidth = Screen.width;
        bannerScreenHeight = Screen.height;
        var config = new LevelPlayBannerAd.Config.Builder()
            .SetSize(LevelPlayAdSize.CreateAdaptiveAdSize())
            //       .SetSize(LevelPlayAdSize.BANNER)
            .SetPosition(LevelPlayBannerPosition.BottomCenter)
            .SetDisplayOnLoad(true)
            .SetRespectSafeArea(true)
            .Build();
        var banner = new LevelPlayBannerAd(configuration.levelPlayBannerAdUnitId, config);
        bannerView = banner;
        bannerLoading = true;
        bannerLoaded = false;
        bannerDeadline = Time.unscaledTime + 60;
        int generation = ++bannerGeneration;
        BannerCreations++;
        LogDiagnostic("Banner load started.");
        // banner.HideAd();
        banner.OnAdLoaded += info => Post(() =>
        {
            if (!alive || generation != bannerGeneration)
            {
                return;
            }

            bannerLoading = false;
            bannerLoaded = true;
            LogDiagnostic("Banner loaded; menuAllowed=" + MenuAllowed);
            if (MenuAllowed)
            {
                ShowBanner();
            }
            else
            {
                HideBanner();
            }
        });
        banner.OnAdLoadFailed += error => Post(() =>
        {
            if (!alive || generation != bannerGeneration)
            {
                return;
            }

            RetryBanner("load failed; SDK code=" + error.ErrorCode + "; msg=" + error.ErrorMessage);
        });
        banner.OnAdDisplayed += _ => Post(() =>
        {
            if (alive && generation == bannerGeneration && MenuAllowed && BannerVisible)
            {
                bannerFailures = 0;
                LogDiagnostic("Banner displayed.");
            }
        });
        banner.OnAdDisplayFailed += (_, error) => Post(() =>
        {
            if (alive && generation == bannerGeneration && MenuAllowed && BannerVisible)
            {
                RetryBanner("display failed; SDK code=" + error.ErrorCode + "; msg=" + error.ErrorMessage);
            }
        });
        try
        {
            banner.LoadAd();
        }
        catch (Exception e)
        {
            RetryBanner("load threw " + e.GetType().Name);
        }
    }

    public void ShowBanner()
    {
        if (!NetworkAvailable || !MenuAllowed || !consentReady)
        {
            HideBanner();
            return;
        }

        if (bannerView == null)
        {
            LoadBanner();
            return;
        }

        if (!bannerLoaded || BannerVisible)
        {
            return;
        }

        try
        {
            bannerView.ShowAd();
            BannerVisible = true;
            LogDiagnostic("Banner show requested.");
        }
        catch (Exception e)
        {
            RetryBanner("show threw " + e.GetType().Name);
        }
    }

    public void HideBanner()
    {
        if (bannerView != null)
        {
            bannerView.HideAd();
        }

        BannerVisible = false;
    }

    public void DestroyBanner()
    {
        bannerGeneration++;
        bannerLoaded = bannerLoading = BannerVisible = false;
        var old = bannerView;
        bannerView = null;
        old?.DestroyAd();
    }

    private void RetryBanner(string reason)
    {
        bannerRetryAt = Time.unscaledTime + RetryDelay(++bannerFailures);
        Debug.LogWarning("[AdsManager] Banner " + reason + "; retry scheduled.", this);
        DestroyBanner();
    }

    public void LoadRewarded()
    {
        if (!NetworkAvailable || !isInitialized || !consentReady || privacyShowing || showing || rewardLoading || rewardedAd != null ||
            Time.unscaledTime < rewardRetryAt)
        {
            return;
        }

        if (!AdsConfiguration.IsLevelPlayIdentifier(configuration.levelPlayRewardedAdUnitId))
        {
            return;
        }

        rewardLoading = true;
        LogDiagnostic("Rewarded load started.");
        rewardDeadline = Time.unscaledTime + 60;
        int generation = ++rewardGeneration;
        try
        {
            var ad = new LevelPlayRewardedAd(configuration.levelPlayRewardedAdUnitId);
            rewardedAd = ad;
            ad.OnAdLoaded += info => Post(() =>
            {
                if (!alive || generation != rewardGeneration)
                {
                    return;
                }

                rewardLoading = false;
                rewardFailures = 0;
                rewardLoadedAt = Time.unscaledTime;
                Status = "Rewarded ready";
                LogDiagnostic("Rewarded loaded and ready.");
            });
            ad.OnAdLoadFailed += error => Post(() =>
            {
                if (!alive || generation != rewardGeneration)
                {
                    return;
                }

                DestroyRewarded();
                rewardRetryAt = Time.unscaledTime + RetryDelay(++rewardFailures);
                LogDiagnostic("Rewarded load failed: " + error);
            });
            ad.LoadAd();
        }
        catch (Exception e)
        {
            DestroyRewarded();
            rewardRetryAt = Time.unscaledTime + RetryDelay(++rewardFailures);
            Debug.LogWarning(e.Message, this);
        }
    }

    public RewardedRequest ShowRewarded(Action<RewardResult> completed) => ShowRewarded(completed, null);

    public RewardedRequest ShowRewarded(Action<RewardResult> completed, Action displayClosed)
    {
        LogDiagnostic("Rewarded show requested; ready=" + IsRewardedReady + "; state=" + RewardedStatus);
        if (!IsRewardedReady)
        {
            completed?.Invoke(RewardResult.Unavailable);
            PrepareRewarded();
            return null;
        }

        ClearClosedReward();
        showing = true;
        HideBanner();
        displayDeadline = Time.unscaledTime + 180;
        var ad = rewardedAd;
        var ticket = new RewardedRequest(completed, displayClosed);
        activeRequest = ticket;
        ad.OnAdClosed += info => Post(() =>
        {
            LogDiagnostic("Rewarded closed; earned=" + ticket.HasEarned);
            if (!alive || activeRequest != ticket)
            {
                return;
            }

            if (ticket.HasEarned)
            {
                FinishDisplay(ad, ticket, false);
                return;
            }

            // Keep one closed SDK object so a late reward remains attributable to this request.
            // Release navigation immediately; a new request/scene/reset invalidates the recipient.
            activeRequest = null;
            showing = false;
            rewardedAd = null;
            closedRequest = ticket;
            closedRewardedAd = ad;
            closedRewardDeadline = Time.unscaledTime + LateRewardWindow;
            ticket.NotifyDisplayClosed();
            LoadRewarded();
        });
        ad.OnAdDisplayFailed += (info, error) => Post(() =>
        {
            LogDiagnostic("Rewarded display failed: " + error);
            FinishDisplay(ad, ticket, true);
        });
        ad.OnAdRewarded += (info, reward) => Post(() =>
        {
            LogDiagnostic("Rewarded earned callback received.");
            if (!alive)
            {
                return;
            }

            if (closedRequest == ticket)
            {
                CompleteClosedReward(true);
                return;
            }

            if (activeRequest != ticket)
            {
                return;
            }

            ticket.Earn();
        });
        try
        {
            ad.ShowAd(configuration.levelPlayRewardedPlacement);
        }
        catch (Exception e)
        {
            FinishDisplay(ad, ticket, true);
            Debug.LogWarning(e.Message, this);
        }

        return ticket;
    }

    public void PrepareRewarded()
    {
        if (!NetworkAvailable)
        {
            return;
        }

        if (!consentReady)
        {
            InitializeAds();
        }
        else if (!isInitialized)
        {
            InitializeSdk();
        }
        else
        {
            LoadRewarded();
        }
    }

    // Preserve the old API for external callers, with the same once-only reward protection.
    public void ShowRewarded(Action onRewardEarned) => ShowRewarded(result =>
    {
        if (result == RewardResult.Earned)
        {
            onRewardEarned?.Invoke();
        }
    });

    private void FinishDisplay(LevelPlayRewardedAd ad, RewardedRequest ticket, bool failed)
    {
        if (!alive || activeRequest != ticket)
        {
            return;
        }

        activeRequest = null;
        showing = false;
        rewardedAd = null;
        ad?.DestroyAd();
        try
        {
            if (failed)
            {
                ticket.Fail();
            }
            else
            {
                ticket.Close();
            }
        }
        finally
        {
            LoadRewarded();
        }
    }

    private void DestroyRewarded()
    {
        rewardGeneration++;
        rewardLoading = false;
        var old = rewardedAd;
        rewardedAd = null;
        old?.DestroyAd();
    }

    private void ClearClosedReward()
    {
        closedRequest?.CancelRecipient();
        closedRequest = null;
        var old = closedRewardedAd;
        closedRewardedAd = null;
        old?.DestroyAd();
    }

    private void CompleteClosedReward(bool earned)
    {
        var ticket = closedRequest;
        var ad = closedRewardedAd;
        closedRequest = null;
        closedRewardedAd = null;
        try
        {
            if (earned)
            {
                ticket?.Earn();
            }
            ticket?.Close();
        }
        finally
        {
            ad?.DestroyAd();
        }
    }

    public bool IsInterstitialReady =>
        NetworkAvailable && isInitialized && consentReady && !privacyShowing && !showing && !interstitialLoading && interstitialAd != null &&
        interstitialAd.IsAdReady();

    public void LoadInterstitial()
    {
        if (!NetworkAvailable || !isInitialized || !consentReady || privacyShowing || showing || interstitialAd != null ||
            Time.unscaledTime < interstitialRetryAt ||
            !AdsConfiguration.IsLevelPlayIdentifier(configuration.levelPlayInterstitialAdUnitId))
        {
            return;
        }

        try
        {
            var ad = new LevelPlayInterstitialAd(configuration.levelPlayInterstitialAdUnitId);
            LogDiagnostic("Interstitial load started.");
            interstitialAd = ad;
            interstitialLoading = true;
            interstitialDeadline = Time.unscaledTime + 60;
            ad.OnAdLoaded += info => Post(() =>
            {
                if (alive && interstitialAd == ad)
                {
                    interstitialLoading = false;
                    interstitialFailures = 0;
                    LogDiagnostic("Interstitial loaded and ready.");
                }
            });
            ad.OnAdLoadFailed += error => Post(() =>
            {
                if (alive && interstitialAd == ad && interstitialLoading)
                {
                    LogDiagnostic("Interstitial load failed: " + error);
                    RetryInterstitial();
                }
            });
            ad.OnAdClosed += info => Post(() =>
            {
                if (alive && interstitialAd == ad && showing)
                {
                    LogDiagnostic("Interstitial closed.");
                    FinishInterstitial();
                }
            });
            ad.OnAdDisplayFailed += (info, error) => Post(() =>
            {
                if (alive && interstitialAd == ad && showing)
                {
                    LogDiagnostic("Interstitial display failed: " + error);
                    FinishInterstitial(true);
                }
            });
            ad.LoadAd();
        }
        catch (Exception e)
        {
            RetryInterstitial();
            Debug.LogWarning(e.Message, this);
        }
    }

    public void ShowInterstitial() => ShowInterstitial(null);

    public void ShowInterstitial(Action completed)
    {
        LogDiagnostic("Interstitial show requested; ready=" + IsInterstitialReady);
        if (!IsInterstitialReady)
        {
            completed?.Invoke();
            LoadInterstitial();
            return;
        }

        showing = true;
        displayDeadline = Time.unscaledTime + 180;
        interstitialCompletion = completed;
        HideBanner();
        try
        {
            interstitialAd.ShowAd();
        }
        catch (Exception e)
        {
            FinishInterstitial(true);
            Debug.LogWarning(e.Message, this);
        }
    }

    private void RetryInterstitial()
    {
        interstitialRetryAt = Time.unscaledTime + RetryDelay(++interstitialFailures);
        DestroyInterstitial();
    }

    private void DestroyInterstitial()
    {
        var old = interstitialAd;
        interstitialAd = null;
        interstitialLoading = false;
        old?.DestroyAd();
    }

    private void FinishInterstitial(bool failed = false)
    {
        showing = false;
        var completed = interstitialCompletion;
        interstitialCompletion = null;
        try
        {
            if (failed)
            {
                RetryInterstitial();
            }
            else
            {
                DestroyInterstitial();
            }
        }
        finally
        {
            completed?.Invoke();
            LoadInterstitial();
        }
    }

    private void OnDestroy()
    {
        if (Instance != this)
        {
            return;
        }

        alive = false;
        consentGeneration++;
        LevelPlay.OnInitSuccess -= OnLevelPlayInitialized;
        LevelPlay.OnInitFailed -= OnLevelPlayInitFailed;
        SceneManager.activeSceneChanged -= SceneChanged;
        activeRequest?.CancelRecipient();
        activeRequest = null;
        ClearClosedReward();
        DestroyBanner();
        DestroyRewarded();
        Instance = null;
        DestroyInterstitial();
        interstitialCompletion = null;
        while (mainThread.TryDequeue(out _))
        {
        }
    }
}
