#nullable enable

using System.Collections.Generic;
using BizTycoon.Core.Domain;

namespace BizTycoon.Core.Application
{

public static class DefaultGameCatalog
{
    public static GameCatalog Create()
    {
        return new GameCatalog
        {
            Businesses = new List<BusinessDefinition>
            {
                new BusinessDefinition
                {
                    Id = "restaurant",
                    Name = "Restaurant Chain",
                    BaseCost = 2_000m,
                    BaseIncomePerTick = 3.0m,
                },
                new BusinessDefinition
                {
                    Id = "factory",
                    Name = "Light Industry Factory",
                    BaseCost = 15_000m,
                    BaseIncomePerTick = 18.0m,
                },
                new BusinessDefinition
                {
                    Id = "ecommerce",
                    Name = "E-Commerce Platform",
                    BaseCost = 60_000m,
                    BaseIncomePerTick = 70.0m,
                },
            },
            Properties = new List<PropertyDefinition>
            {
                new PropertyDefinition
                {
                    Id = "suburban_apartment",
                    Name = "Suburban Apartment",
                    PurchaseCost = 18_000m,
                    Units = 12,
                    BaseRentPerUnitPerDay = 38m,
                    MaintenancePerDay = 80m,
                },
                new PropertyDefinition
                {
                    Id = "urban_tower",
                    Name = "Urban Tower",
                    PurchaseCost = 140_000m,
                    Units = 60,
                    BaseRentPerUnitPerDay = 95m,
                    MaintenancePerDay = 600m,
                },
            },
            LoanProducts = new List<LoanProductDefinition>
            {
                new LoanProductDefinition
                {
                    Id = "short_loan",
                    Name = "Short Loan",
                    Principal = 8_000m,
                    Apr = 0.24m,
                    TermDays = 14,
                    MinimumReputation = 20m,
                },
                new LoanProductDefinition
                {
                    Id = "business_loan",
                    Name = "Business Loan",
                    Principal = 50_000m,
                    Apr = 0.12m,
                    TermDays = 30,
                    MinimumReputation = 45m,
                },
            },
            Events = new List<EventDefinition>
            {
                new EventDefinition
                {
                    Id = "supply_shortage",
                    Name = "Supply Shortage",
                    Weight = 1.0m,
                    DemandMultiplier = 0.92m,
                    MarketShockMultiplier = 0.95m,
                    DurationDays = 2,
                    ReputationDelta = -2m,
                },
                new EventDefinition
                {
                    Id = "consumer_trend",
                    Name = "Consumer Trend",
                    Weight = 1.2m,
                    DemandMultiplier = 1.08m,
                    MarketShockMultiplier = 1.03m,
                    DurationDays = 2,
                    ReputationDelta = 1m,
                },
                new EventDefinition
                {
                    Id = "regulatory_crackdown",
                    Name = "Regulatory Crackdown",
                    Weight = 0.6m,
                    DemandMultiplier = 0.85m,
                    MarketShockMultiplier = 0.90m,
                    DurationDays = 3,
                    ReputationDelta = -4m,
                },
                new EventDefinition
                {
                    Id = "tech_breakthrough",
                    Name = "Tech Breakthrough",
                    Weight = 0.8m,
                    DemandMultiplier = 1.12m,
                    MarketShockMultiplier = 1.07m,
                    DurationDays = 3,
                    ReputationDelta = 3m,
                },
            },
            MarketAssets = new List<MarketAssetState>
            {
                new MarketAssetState
                {
                    AssetId = "gbi",
                    Name = "Global Bluechip Index",
                    AssetType = MarketAssetType.Stock,
                    Price = 100m,
                    Volatility = 0.008m,
                    TrendBias = 0.0004m,
                },
                new MarketAssetState
                {
                    AssetId = "retailx",
                    Name = "RetailX Growth",
                    AssetType = MarketAssetType.Stock,
                    Price = 40m,
                    Volatility = 0.012m,
                    TrendBias = 0.0006m,
                },
                new MarketAssetState
                {
                    AssetId = "coinz",
                    Name = "CoinZ",
                    AssetType = MarketAssetType.Crypto,
                    Price = 25m,
                    Volatility = 0.025m,
                    TrendBias = 0.0008m,
                },
            },
        };
    }
}
}



