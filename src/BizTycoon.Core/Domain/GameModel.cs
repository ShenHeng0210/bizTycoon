#nullable enable

using System;
using System.Collections.Generic;

namespace BizTycoon.Core.Domain
{

public static class GameConstants
{
    public const int SaveVersion = 1;
    public const int InGameSecondsPerDay = 3600;
    public const int OfflineCapSeconds = 8 * 60 * 60;
    public const decimal WeeklyTaxRate = 0.18m;
    public const decimal MinOccupancy = 0.35m;
    public const decimal MaxOccupancy = 0.98m;
    public const decimal UpgradeGrowthFactor = 1.15m;
    public const decimal IncomeLevelExponent = 1.12m;
}

public enum EconomyCycle
{
    Stable = 0,
    Boom = 1,
    Slowdown = 2,
    Recession = 3,
}

public enum MarketAssetType
{
    Stock = 0,
    Crypto = 1,
}

public enum RewardedRewardType
{
    ProductivityBoost = 0,
    CashInjection = 1,
    DebtReliefToken = 2,
}

[Serializable]
public class SaveState
{
    public int Version { get; set; } = GameConstants.SaveVersion;
    public long LastUtcUnix { get; set; }
    public PlayerState Player { get; set; } = new PlayerState();
    public List<OwnedBusinessState> Businesses { get; set; } = new List<OwnedBusinessState>();
    public List<PropertyState> Properties { get; set; } = new List<PropertyState>();
    public List<LoanState> Loans { get; set; } = new List<LoanState>();
    public List<PortfolioPosition> Portfolio { get; set; } = new List<PortfolioPosition>();
    public ReputationState Reputation { get; set; } = new ReputationState();
    public EconomyState Economy { get; set; } = new EconomyState();
    public GoalState Goals { get; set; } = new GoalState();
    public MonetizationState Monetization { get; set; } = new MonetizationState();
    public string IntegrityHash { get; set; } = string.Empty;
}

[Serializable]
public class PlayerState
{
    public decimal Cash { get; set; } = 5_000m;
    public decimal NetWorth { get; set; } = 5_000m;
    public decimal LifetimeRevenue { get; set; }
    public decimal LifetimeExpenses { get; set; }
    public int CurrentDay { get; set; }
    public int SecondsIntoDay { get; set; }
    public int ConsecutiveNegativeCashDays { get; set; }
    public int MissedLoanPayments { get; set; }
}

[Serializable]
public class OwnedBusinessState
{
    public string BusinessId { get; set; } = string.Empty;
    public bool Owned { get; set; }
    public int Level { get; set; }
    public int ManagerLevel { get; set; }
    public decimal StaffingEffect { get; set; } = 1.0m;
}

[Serializable]
public class PropertyState
{
    public string PropertyId { get; set; } = string.Empty;
    public bool Owned { get; set; }
    public int Level { get; set; }
    public int Units { get; set; }
    public decimal Occupancy { get; set; } = 0.60m;
    public decimal RentPerUnit { get; set; }
    public decimal MaintenancePerDay { get; set; }
}

[Serializable]
public class LoanState
{
    public string LoanId { get; set; } = string.Empty;
    public string ProductId { get; set; } = string.Empty;
    public decimal Principal { get; set; }
    public decimal RemainingPrincipal { get; set; }
    public decimal Apr { get; set; }
    public int TermDays { get; set; }
    public int DaysRemaining { get; set; }
    public decimal DailyPayment { get; set; }
    public bool Defaulted { get; set; }
}

[Serializable]
public class PortfolioPosition
{
    public string AssetId { get; set; } = string.Empty;
    public decimal Units { get; set; }
    public decimal AveragePrice { get; set; }
}

[Serializable]
public class ReputationState
{
    public decimal Score { get; set; } = 50m;
}

[Serializable]
public class EconomyState
{
    public EconomyCycle CurrentCycle { get; set; } = EconomyCycle.Stable;
    public int DaysInCurrentCycle { get; set; }
    public decimal ProfitSinceLastTax { get; set; }
    public decimal TaxDeductions { get; set; }
    public bool Bankrupt { get; set; }
    public int GlobalTick { get; set; }
    public int ProductivityBoostSecondsRemaining { get; set; }
    public List<ActiveEventState> ActiveEvents { get; set; } = new List<ActiveEventState>();
    public List<MarketAssetState> Market { get; set; } = new List<MarketAssetState>();
}

[Serializable]
public class GoalState
{
    public bool FirstMillionReached { get; set; }
    public bool BillionaireReached { get; set; }
}

[Serializable]
public class MonetizationState
{
    public int RewardedAdsWatchedToday { get; set; }
    public int RewardedAdsDayStamp { get; set; }
    public bool AdsRemoved { get; set; }
    public int DebtReliefTokens { get; set; }
    public bool StarterPackOwned { get; set; }
}

[Serializable]
public class ActiveEventState
{
    public string EventId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal DemandMultiplier { get; set; } = 1.0m;
    public decimal MarketShockMultiplier { get; set; } = 1.0m;
    public int RemainingSeconds { get; set; }
}

[Serializable]
public class MarketAssetState
{
    public string AssetId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public MarketAssetType AssetType { get; set; }
    public decimal Price { get; set; }
    public decimal Volatility { get; set; }
    public decimal TrendBias { get; set; }
}

[Serializable]
public class BusinessDefinition
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal BaseCost { get; set; }
    public decimal BaseIncomePerTick { get; set; }
}

[Serializable]
public class PropertyDefinition
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal PurchaseCost { get; set; }
    public int Units { get; set; }
    public decimal BaseRentPerUnitPerDay { get; set; }
    public decimal MaintenancePerDay { get; set; }
}

[Serializable]
public class LoanProductDefinition
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Principal { get; set; }
    public decimal Apr { get; set; }
    public int TermDays { get; set; }
    public decimal MinimumReputation { get; set; }
}

[Serializable]
public class EventDefinition
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Weight { get; set; }
    public decimal DemandMultiplier { get; set; } = 1.0m;
    public decimal MarketShockMultiplier { get; set; } = 1.0m;
    public int DurationDays { get; set; } = 1;
    public decimal ReputationDelta { get; set; }
}

[Serializable]
public class MarketAssetQuote
{
    public string AssetId { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal Volatility { get; set; }
}

[Serializable]
public class GameContext
{
    public EconomyCycle CurrentCycle { get; set; }
    public decimal Reputation { get; set; }
    public decimal DebtRatio { get; set; }
    public int CurrentDay { get; set; }
}

[Serializable]
public class GameEvent
{
    public string EventId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal DemandMultiplier { get; set; } = 1.0m;
    public decimal MarketShockMultiplier { get; set; } = 1.0m;
    public decimal ReputationDelta { get; set; }
    public int DurationSeconds { get; set; }
}

[Serializable]
public class GameCatalog
{
    public List<BusinessDefinition> Businesses { get; set; } = new List<BusinessDefinition>();
    public List<PropertyDefinition> Properties { get; set; } = new List<PropertyDefinition>();
    public List<LoanProductDefinition> LoanProducts { get; set; } = new List<LoanProductDefinition>();
    public List<EventDefinition> Events { get; set; } = new List<EventDefinition>();
    public List<MarketAssetState> MarketAssets { get; set; } = new List<MarketAssetState>();
}

public static class EconomyMath
{
    public static decimal Pow(decimal baseValue, decimal exponent)
    {
        var value = Math.Pow((double)baseValue, (double)exponent);
        return (decimal)value;
    }

    public static decimal Clamp(decimal value, decimal min, decimal max)
    {
        if (value < min)
        {
            return min;
        }

        if (value > max)
        {
            return max;
        }

        return value;
    }
}
}



