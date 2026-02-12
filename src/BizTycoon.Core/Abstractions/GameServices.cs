#nullable enable

using System.Collections.Generic;
using BizTycoon.Core.Domain;

namespace BizTycoon.Core.Abstractions
{

public interface IEconomyService
{
    EconomySnapshot Tick(int seconds);
    PurchaseResult BuyBusiness(string businessId);
    PurchaseResult UpgradeBusiness(string businessId);
    PurchaseResult HireManager(string businessId);
    PurchaseResult BuyProperty(string propertyId);
    PurchaseResult UpgradeProperty(string propertyId);
    LoanResult TakeLoan(string loanProductId);
    RepaymentResult RepayLoan(string loanId, decimal amount);
    RecoveryResult AttemptEmergencyRecovery();
}

public interface IMarketService
{
    IReadOnlyList<MarketAssetQuote> GetQuotes();
    TradeResult BuyAsset(string assetId, decimal amount);
    TradeResult SellAsset(string assetId, decimal amount);
}

public interface IEventService
{
    IReadOnlyList<GameEvent> RollEvents(GameContext context, int tickCount);
}

public interface ISaveService
{
    SaveState Load();
    void Save(SaveState state);
    SaveValidationResult Validate(SaveState state);
}

public interface IMonetizationService
{
    RewardedAdResult TryGrantReward(RewardedRewardType rewardType, int currentDay);
    PurchaseEntitlementResult GrantEntitlement(string productId);
}

public interface IAnalyticsService
{
    void Track(string eventName, IReadOnlyDictionary<string, object> payload);
}
}



