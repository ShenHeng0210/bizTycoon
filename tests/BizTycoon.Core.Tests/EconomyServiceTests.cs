using System;
using System.IO;
using System.Linq;
using BizTycoon.Core.Application;
using BizTycoon.Core.Domain;
using BizTycoon.Core.Infrastructure;

namespace BizTycoon.Core.Tests;

public class EconomyServiceTests
{
    [Test]
    public void UpgradeCost_UsesConfiguredGrowthFormula_AndIncomeScalesWithLevel()
    {
        var runtime = CreateRuntime();
        runtime.SaveState.Player.Cash = 500_000m;
        var economy = (EconomyService)runtime.EconomyService;

        var bought = economy.BuyBusiness("restaurant");
        Assert.That(bought.Success, Is.True);

        var expectedUpgradeCost = 2_000m * EconomyMath.Pow(1.15m, 1m);
        var actualUpgradeCost = economy.GetUpgradeCost("restaurant");
        Assert.That(actualUpgradeCost, Is.EqualTo(expectedUpgradeCost).Within(0.0001m));

        var level1CashBefore = runtime.SaveState.Player.Cash;
        var level1Tick = economy.Tick(1);
        var level1Income = level1Tick.Cash - level1CashBefore;

        var upgraded = economy.UpgradeBusiness("restaurant");
        Assert.That(upgraded.Success, Is.True);

        var level2CashBefore = runtime.SaveState.Player.Cash;
        var level2Tick = economy.Tick(1);
        var level2Income = level2Tick.Cash - level2CashBefore;

        Assert.That(level2Income, Is.GreaterThan(level1Income));
    }

    [Test]
    public void HiringManagers_IncreasesStaffingIncome_AndRespectsCap()
    {
        var runtime = CreateRuntime();
        runtime.SaveState.Player.Cash = 500_000m;
        var economy = (EconomyService)runtime.EconomyService;

        Assert.That(economy.BuyBusiness("restaurant").Success, Is.True);

        var baselineCash = runtime.SaveState.Player.Cash;
        economy.Tick(1);
        var baselineIncome = runtime.SaveState.Player.Cash - baselineCash;

        var firstManager = economy.HireManager("restaurant");
        Assert.That(firstManager.Success, Is.True);
        Assert.That(runtime.SaveState.Businesses.First(x => x.BusinessId == "restaurant").ManagerLevel, Is.EqualTo(1));

        var managedCash = runtime.SaveState.Player.Cash;
        economy.Tick(1);
        var managedIncome = runtime.SaveState.Player.Cash - managedCash;
        Assert.That(managedIncome, Is.GreaterThan(baselineIncome));

        for (var i = 0; i < 4; i++)
        {
            var hire = economy.HireManager("restaurant");
            Assert.That(hire.Success, Is.True);
        }

        var capped = economy.HireManager("restaurant");
        Assert.That(capped.Success, Is.False);
        Assert.That(capped.Reason, Is.EqualTo("Manager level cap reached."));
    }

    [Test]
    public void WeeklyTax_AppliesOnlyToPositiveTaxableProfit()
    {
        var runtime = CreateRuntime();
        var economy = (EconomyService)runtime.EconomyService;

        runtime.SaveState.Player.Cash = 10_000m;
        runtime.SaveState.Player.CurrentDay = 6;
        runtime.SaveState.Player.SecondsIntoDay = GameConstants.InGameSecondsPerDay - 1;
        runtime.SaveState.Economy.ProfitSinceLastTax = 10_000m;
        runtime.SaveState.Economy.TaxDeductions = 100m;

        var snapshot = economy.Tick(1);
        var expectedTax = Math.Max(0m, (10_000m * GameConstants.WeeklyTaxRate) - 100m);
        Assert.That(snapshot.Cash, Is.EqualTo(10_000m - expectedTax).Within(0.5m));

        runtime.SaveState.Player.Cash = 5_000m;
        runtime.SaveState.Player.CurrentDay = 13;
        runtime.SaveState.Player.SecondsIntoDay = GameConstants.InGameSecondsPerDay - 1;
        runtime.SaveState.Economy.ProfitSinceLastTax = -500m;
        runtime.SaveState.Economy.TaxDeductions = 0m;
        var noTaxSnapshot = economy.Tick(1);
        Assert.That(noTaxSnapshot.Cash, Is.EqualTo(5_000m).Within(0.5m));
    }

    [Test]
    public void LoanFlow_AmortizesAndTracksMissedPayments()
    {
        var runtime = CreateRuntime();
        var economy = (EconomyService)runtime.EconomyService;
        runtime.SaveState.Reputation.Score = 80m;

        var loan = economy.TakeLoan("short_loan");
        Assert.That(loan.Success, Is.True);
        Assert.That(runtime.SaveState.Loans, Has.Count.EqualTo(1));

        var loanId = runtime.SaveState.Loans[0].LoanId;
        var repay = economy.RepayLoan(loanId, 1_000m);
        Assert.That(repay.Success, Is.True);
        Assert.That(repay.AmountPaid, Is.GreaterThan(0m));

        runtime.SaveState.Player.Cash = 0m;
        economy.Tick(GameConstants.InGameSecondsPerDay);
        Assert.That(runtime.SaveState.Player.MissedLoanPayments, Is.EqualTo(1));
    }

    [Test]
    public void EventDemandModifier_AndReputationClamp_AreApplied()
    {
        var runtimeA = CreateRuntime();
        var econA = (EconomyService)runtimeA.EconomyService;
        runtimeA.SaveState.Player.Cash = 100_000m;
        econA.BuyBusiness("restaurant");
        var baselineBefore = runtimeA.SaveState.Player.Cash;
        econA.Tick(1);
        var baselineIncome = runtimeA.SaveState.Player.Cash - baselineBefore;

        var runtimeB = CreateRuntime();
        var econB = (EconomyService)runtimeB.EconomyService;
        runtimeB.SaveState.Player.Cash = 100_000m;
        econB.BuyBusiness("restaurant");
        runtimeB.SaveState.Economy.ActiveEvents.Add(new ActiveEventState
        {
            EventId = "test_negative_demand",
            Name = "Demand Shock",
            DemandMultiplier = 0.5m,
            MarketShockMultiplier = 1.0m,
            RemainingSeconds = 10,
        });

        var eventBefore = runtimeB.SaveState.Player.Cash;
        econB.Tick(1);
        var eventIncome = runtimeB.SaveState.Player.Cash - eventBefore;
        Assert.That(eventIncome, Is.LessThan(baselineIncome));

        runtimeB.SaveState.Reputation.Score = 3m;
        runtimeB.SaveState.Portfolio.Add(new PortfolioPosition { AssetId = "gbi", Units = 50m, AveragePrice = 100m });
        runtimeB.SaveState.Player.Cash = -1_000m;
        var recovery = econB.AttemptEmergencyRecovery();
        Assert.That(recovery.Success, Is.True);
        Assert.That(runtimeB.SaveState.Reputation.Score, Is.GreaterThanOrEqualTo(0m));
    }

    [Test]
    public void OfflineTick_IsCappedAtEightHours()
    {
        var runtime = CreateRuntime();
        var economy = (EconomyService)runtime.EconomyService;

        var snapshot = economy.Tick(GameConstants.OfflineCapSeconds + 7_200);
        Assert.That(snapshot.SecondsSimulated, Is.EqualTo(GameConstants.OfflineCapSeconds));
    }

    [Test]
    public void ThirtyDayBalancedRun_DoesNotBankruptPlayer()
    {
        var runtime = CreateRuntime();
        var economy = (EconomyService)runtime.EconomyService;
        runtime.SaveState.Player.Cash = 100_000m;

        Assert.That(economy.BuyBusiness("restaurant").Success, Is.True);
        Assert.That(economy.UpgradeBusiness("restaurant").Success, Is.True);
        Assert.That(economy.BuyProperty("suburban_apartment").Success, Is.True);
        Assert.That(runtime.MarketService.BuyAsset("gbi", 5_000m).Success, Is.True);
        Assert.That(economy.TakeLoan("short_loan").Success, Is.True);

        for (var day = 0; day < 30; day++)
        {
            if (day % 5 == 0 && runtime.SaveState.Player.Cash > economy.GetUpgradeCost("restaurant"))
            {
                economy.UpgradeBusiness("restaurant");
            }

            economy.Tick(GameConstants.InGameSecondsPerDay);
            if (runtime.SaveState.Economy.Bankrupt)
            {
                break;
            }
        }

        Assert.That(runtime.SaveState.Economy.Bankrupt, Is.False);
        Assert.That(runtime.SaveState.Player.NetWorth, Is.GreaterThan(0m));
    }

    [Test]
    public void HighLeverageScenario_TriggersBankruptcy_AndAllowsRecovery()
    {
        var runtime = CreateRuntime();
        var economy = (EconomyService)runtime.EconomyService;
        runtime.SaveState.Reputation.Score = 90m;

        Assert.That(economy.TakeLoan("business_loan").Success, Is.True);
        Assert.That(economy.TakeLoan("business_loan").Success, Is.True);

        runtime.MarketService.BuyAsset("gbi", 40_000m);
        runtime.SaveState.Player.Cash = -2_000m;
        economy.Tick(GameConstants.InGameSecondsPerDay * 3);

        Assert.That(runtime.SaveState.Economy.Bankrupt, Is.True);

        var recovery = economy.AttemptEmergencyRecovery();
        Assert.That(recovery.Success, Is.True);
        Assert.That(runtime.SaveState.Economy.Bankrupt, Is.False);
    }

    [Test]
    public void SaveLoad_RemainsConsistentAcrossHundredResumes()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), "biztycoon-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        var savePath = Path.Combine(tempDir, "save.json");

        var catalog = DefaultGameCatalog.Create();
        var state = GameBootstrap.CreateInitialState(catalog);
        var saveService = new JsonSaveService(savePath);
        var eventService = new EventService(catalog.Events, seed: 77);
        var marketService = new MarketService(state, catalog.MarketAssets, seed: 88);
        var economy = new EconomyService(state, catalog, eventService, marketService);
        economy.BuyBusiness("restaurant");
        economy.Tick(500);

        for (var i = 0; i < 100; i++)
        {
            saveService.Save(state);
            var loaded = saveService.Load();
            Assert.That(loaded.Player.Cash, Is.EqualTo(state.Player.Cash).Within(0.0001m));
            Assert.That(loaded.Player.CurrentDay, Is.EqualTo(state.Player.CurrentDay));
            state = loaded;
        }
    }

    [Test]
    public void RewardedAds_RespectDailyCap_AndIapEntitlementsPersist()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), "biztycoon-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        var savePath = Path.Combine(tempDir, "save.json");

        var catalog = DefaultGameCatalog.Create();
        var state = GameBootstrap.CreateInitialState(catalog);
        var saveService = new JsonSaveService(savePath);
        var monetization = new MonetizationService(state);

        for (var i = 0; i < 5; i++)
        {
            var result = monetization.TryGrantReward(RewardedRewardType.CashInjection, currentDay: 0);
            Assert.That(result.Success, Is.True);
        }

        var capped = monetization.TryGrantReward(RewardedRewardType.CashInjection, currentDay: 0);
        Assert.That(capped.Success, Is.False);

        var entitlement = monetization.GrantEntitlement("remove_ads");
        Assert.That(entitlement.Success, Is.True);
        saveService.Save(state);

        var loaded = saveService.Load();
        Assert.That(loaded.Monetization.AdsRemoved, Is.True);
    }

    private static GameRuntime CreateRuntime()
    {
        var catalog = DefaultGameCatalog.Create();
        var state = GameBootstrap.CreateInitialState(catalog);
        var eventService = new EventService(catalog.Events, seed: 1234);
        var marketService = new MarketService(state, catalog.MarketAssets, seed: 4321);
        var economy = new EconomyService(state, catalog, eventService, marketService);

        return new GameRuntime
        {
            SaveState = state,
            Catalog = catalog,
            EventService = eventService,
            MarketService = marketService,
            EconomyService = economy,
            SaveService = new JsonSaveService(Path.Combine(Path.GetTempPath(), "biztycoon-tests", Guid.NewGuid().ToString("N"), "save.json")),
            MonetizationService = new MonetizationService(state),
            AnalyticsService = new BufferedAnalyticsService(),
        };
    }
}
