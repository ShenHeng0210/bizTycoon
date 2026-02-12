#nullable enable

using System.Collections.Generic;
using BizTycoon.Core.Abstractions;
using BizTycoon.Core.Domain;

namespace BizTycoon.Core.Infrastructure
{

public class MonetizationService : IMonetizationService
{
    private const int DailyAdCap = 5;
    private readonly SaveState _state;

    public MonetizationService(SaveState state)
    {
        _state = state;
    }

    public RewardedAdResult TryGrantReward(RewardedRewardType rewardType, int currentDay)
    {
        if (_state.Monetization.RewardedAdsDayStamp != currentDay)
        {
            _state.Monetization.RewardedAdsDayStamp = currentDay;
            _state.Monetization.RewardedAdsWatchedToday = 0;
        }

        if (_state.Monetization.RewardedAdsWatchedToday >= DailyAdCap)
        {
            return new RewardedAdResult
            {
                Success = false,
                Reason = "Daily ad cap reached.",
                AdsRemainingToday = 0,
            };
        }

        _state.Monetization.RewardedAdsWatchedToday += 1;
        ApplyReward(rewardType);
        return new RewardedAdResult
        {
            Success = true,
            AdsRemainingToday = DailyAdCap - _state.Monetization.RewardedAdsWatchedToday,
        };
    }

    public PurchaseEntitlementResult GrantEntitlement(string productId)
    {
        switch (productId)
        {
            case "remove_ads":
                _state.Monetization.AdsRemoved = true;
                return new PurchaseEntitlementResult { Success = true };
            case "starter_pack":
                _state.Monetization.StarterPackOwned = true;
                _state.Player.Cash += 12_500m;
                _state.Monetization.DebtReliefTokens += 1;
                return new PurchaseEntitlementResult { Success = true };
            case "debt_relief_bundle":
                _state.Monetization.DebtReliefTokens += 3;
                return new PurchaseEntitlementResult { Success = true };
            default:
                return new PurchaseEntitlementResult
                {
                    Success = false,
                    Reason = "Unknown product id.",
                };
        }
    }

    private void ApplyReward(RewardedRewardType rewardType)
    {
        switch (rewardType)
        {
            case RewardedRewardType.ProductivityBoost:
                _state.Economy.ProductivityBoostSecondsRemaining += 600;
                break;
            case RewardedRewardType.CashInjection:
                _state.Player.Cash += 2_500m;
                break;
            case RewardedRewardType.DebtReliefToken:
                _state.Monetization.DebtReliefTokens += 1;
                break;
        }
    }
}

public class BufferedAnalyticsService : IAnalyticsService
{
    private readonly List<AnalyticsEvent> _events = new List<AnalyticsEvent>();

    public void Track(string eventName, IReadOnlyDictionary<string, object> payload)
    {
        _events.Add(new AnalyticsEvent
        {
            EventName = eventName,
            Payload = new Dictionary<string, object>(payload),
        });
    }

    public IReadOnlyList<AnalyticsEvent> Flush()
    {
        var snapshot = _events.ToArray();
        _events.Clear();
        return snapshot;
    }
}

public class AnalyticsEvent
{
    public string EventName { get; set; } = string.Empty;
    public IReadOnlyDictionary<string, object> Payload { get; set; } = new Dictionary<string, object>();
}
}



