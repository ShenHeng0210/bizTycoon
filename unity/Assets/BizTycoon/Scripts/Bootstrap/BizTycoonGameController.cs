using System;
using System.Collections.Generic;
using System.IO;
using BizTycoon.Core.Abstractions;
using BizTycoon.Core.Application;
using BizTycoon.Core.Domain;
using BizTycoon.Core.Infrastructure;
using BizTycoon.Unity.Config;
using BizTycoon.Unity.UI;
using UnityEngine;

namespace BizTycoon.Unity.Bootstrap
{
    public class BizTycoonGameController : MonoBehaviour
    {
        [SerializeField] private GameCatalogAsset catalogAsset;
        [SerializeField] private List<ScreenBase> screens = new List<ScreenBase>();
        [SerializeField] private bool autoSave = true;
        [SerializeField] private float autoSaveIntervalSeconds = 30f;

        public event Action<EconomySnapshot> SnapshotUpdated;

        public SaveState SaveState => runtime.SaveState;
        public EconomySnapshot LastSnapshot { get; private set; }

        private GameRuntime runtime;
        private float tickAccumulator;
        private float saveAccumulator;
        private bool isInitialized;
        private bool isPaused;

        private EconomyService Economy => runtime.EconomyService as EconomyService;
        private MarketService Market => runtime.MarketService as MarketService;
        private MonetizationService Monetization => runtime.MonetizationService as MonetizationService;

        private void Awake()
        {
            Initialize();
        }

        private void Start()
        {
            if (!isInitialized)
            {
                return;
            }

            foreach (var screen in screens)
            {
                if (screen == null)
                {
                    continue;
                }

                screen.Initialize(this);
            }

            LastSnapshot = Economy.Tick(0);
            PushSnapshot(LastSnapshot);
        }

        private void Update()
        {
            if (!isInitialized || isPaused)
            {
                return;
            }

            tickAccumulator += Time.deltaTime;
            while (tickAccumulator >= 1f)
            {
                tickAccumulator -= 1f;
                LastSnapshot = Economy.Tick(1);
                PushSnapshot(LastSnapshot);
            }

            if (!autoSave)
            {
                return;
            }

            saveAccumulator += Time.deltaTime;
            if (saveAccumulator >= autoSaveIntervalSeconds)
            {
                saveAccumulator = 0f;
                Save();
            }
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            isPaused = pauseStatus;
            if (pauseStatus)
            {
                Save();
                return;
            }

            var nowUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var delta = (int)Math.Max(0L, nowUnix - runtime.SaveState.LastUtcUnix);
            if (delta > 0)
            {
                LastSnapshot = Economy.Tick(delta);
                PushSnapshot(LastSnapshot);
            }
        }

        private void OnApplicationQuit()
        {
            Save();
        }

        public PurchaseResult BuyBusiness(string businessId)
        {
            var result = Economy.BuyBusiness(businessId);
            TrackAction("buy_business", result.Success, businessId);
            ForceRefresh();
            return result;
        }

        public PurchaseResult UpgradeBusiness(string businessId)
        {
            var result = Economy.UpgradeBusiness(businessId);
            TrackAction("upgrade_business", result.Success, businessId);
            ForceRefresh();
            return result;
        }

        public PurchaseResult HireManager(string businessId)
        {
            var result = Economy.HireManager(businessId);
            TrackAction("hire_manager", result.Success, businessId);
            ForceRefresh();
            return result;
        }

        public PurchaseResult BuyProperty(string propertyId)
        {
            var result = Economy.BuyProperty(propertyId);
            TrackAction("buy_property", result.Success, propertyId);
            ForceRefresh();
            return result;
        }

        public PurchaseResult UpgradeProperty(string propertyId)
        {
            var result = Economy.UpgradeProperty(propertyId);
            TrackAction("upgrade_property", result.Success, propertyId);
            ForceRefresh();
            return result;
        }

        public LoanResult TakeLoan(string loanProductId)
        {
            var result = Economy.TakeLoan(loanProductId);
            TrackAction("take_loan", result.Success, loanProductId);
            ForceRefresh();
            return result;
        }

        public RepaymentResult RepayLoan(string loanId, decimal amount)
        {
            var result = Economy.RepayLoan(loanId, amount);
            TrackAction("repay_loan", result.Success, loanId);
            ForceRefresh();
            return result;
        }

        public TradeResult BuyAsset(string assetId, decimal amount)
        {
            var result = Market.BuyAsset(assetId, amount);
            TrackAction("buy_asset", result.Success, assetId);
            ForceRefresh();
            return result;
        }

        public TradeResult SellAsset(string assetId, decimal amount)
        {
            var result = Market.SellAsset(assetId, amount);
            TrackAction("sell_asset", result.Success, assetId);
            ForceRefresh();
            return result;
        }

        public RewardedAdResult WatchRewardedAd(RewardedRewardType rewardType)
        {
            var result = Monetization.TryGrantReward(rewardType, runtime.SaveState.Player.CurrentDay);
            TrackAction("rewarded_ad", result.Success, rewardType.ToString());
            ForceRefresh();
            return result;
        }

        public RecoveryResult AttemptEmergencyRecovery()
        {
            var result = Economy.AttemptEmergencyRecovery();
            TrackAction("emergency_recovery", result.Success, "emergency");
            ForceRefresh();
            return result;
        }

        public void Save()
        {
            if (!isInitialized)
            {
                return;
            }

            runtime.SaveService.Save(runtime.SaveState);
        }

        public IReadOnlyList<MarketAssetQuote> GetMarketQuotes()
        {
            return runtime.MarketService.GetQuotes();
        }

        private void Initialize()
        {
            if (isInitialized)
            {
                return;
            }

            var catalog = catalogAsset != null ? catalogAsset.ToGameCatalog() : DefaultGameCatalog.Create();
            var savePath = Path.Combine(Application.persistentDataPath, "savegame.json");
            var saveService = new JsonSaveService(savePath);
            var state = saveService.Load();
            state.Version = GameConstants.SaveVersion;

            var eventService = new EventService(catalog.Events, seed: 1337);
            var marketService = new MarketService(state, catalog.MarketAssets, seed: 4107);
            var economyService = new EconomyService(state, catalog, eventService, marketService);

            runtime = new GameRuntime
            {
                Catalog = catalog,
                SaveService = saveService,
                SaveState = state,
                EventService = eventService,
                MarketService = marketService,
                EconomyService = economyService,
                MonetizationService = new MonetizationService(state),
                AnalyticsService = new BufferedAnalyticsService(),
            };

            isInitialized = true;
        }

        private void ForceRefresh()
        {
            LastSnapshot = Economy.Tick(0);
            PushSnapshot(LastSnapshot);
        }

        private void PushSnapshot(EconomySnapshot snapshot)
        {
            SnapshotUpdated?.Invoke(snapshot);
        }

        private void TrackAction(string actionName, bool success, string targetId)
        {
            runtime.AnalyticsService.Track(
                actionName,
                new Dictionary<string, object>
                {
                    { "success", success },
                    { "target", targetId },
                    { "day", runtime.SaveState.Player.CurrentDay },
                    { "cash", runtime.SaveState.Player.Cash },
                });
        }
    }
}
