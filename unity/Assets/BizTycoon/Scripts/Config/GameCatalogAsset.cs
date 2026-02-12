using System;
using System.Collections.Generic;
using BizTycoon.Core.Domain;
using UnityEngine;

namespace BizTycoon.Unity.Config
{
    [CreateAssetMenu(fileName = "GameCatalog", menuName = "BizTycoon/Game Catalog")]
    public class GameCatalogAsset : ScriptableObject
    {
        [SerializeField] private List<BusinessEntry> businesses = new List<BusinessEntry>();
        [SerializeField] private List<PropertyEntry> properties = new List<PropertyEntry>();
        [SerializeField] private List<LoanProductEntry> loanProducts = new List<LoanProductEntry>();
        [SerializeField] private List<EventEntry> events = new List<EventEntry>();
        [SerializeField] private List<MarketAssetEntry> marketAssets = new List<MarketAssetEntry>();

        public GameCatalog ToGameCatalog()
        {
            var catalog = new GameCatalog();

            foreach (var item in businesses)
            {
                catalog.Businesses.Add(new BusinessDefinition
                {
                    Id = item.id,
                    Name = item.name,
                    BaseCost = (decimal)item.baseCost,
                    BaseIncomePerTick = (decimal)item.baseIncomePerTick,
                });
            }

            foreach (var item in properties)
            {
                catalog.Properties.Add(new PropertyDefinition
                {
                    Id = item.id,
                    Name = item.name,
                    PurchaseCost = (decimal)item.purchaseCost,
                    Units = item.units,
                    BaseRentPerUnitPerDay = (decimal)item.baseRentPerUnitPerDay,
                    MaintenancePerDay = (decimal)item.maintenancePerDay,
                });
            }

            foreach (var item in loanProducts)
            {
                catalog.LoanProducts.Add(new LoanProductDefinition
                {
                    Id = item.id,
                    Name = item.name,
                    Principal = (decimal)item.principal,
                    Apr = (decimal)item.apr,
                    TermDays = item.termDays,
                    MinimumReputation = (decimal)item.minimumReputation,
                });
            }

            foreach (var item in events)
            {
                catalog.Events.Add(new EventDefinition
                {
                    Id = item.id,
                    Name = item.name,
                    Weight = (decimal)item.weight,
                    DemandMultiplier = (decimal)item.demandMultiplier,
                    MarketShockMultiplier = (decimal)item.marketShockMultiplier,
                    DurationDays = item.durationDays,
                    ReputationDelta = (decimal)item.reputationDelta,
                });
            }

            foreach (var item in marketAssets)
            {
                catalog.MarketAssets.Add(new MarketAssetState
                {
                    AssetId = item.assetId,
                    Name = item.name,
                    AssetType = item.assetType,
                    Price = (decimal)item.price,
                    Volatility = (decimal)item.volatility,
                    TrendBias = (decimal)item.trendBias,
                });
            }

            return catalog;
        }

        [ContextMenu("Load Default Catalog Values")]
        public void LoadDefaultValues()
        {
            var defaults = BizTycoon.Core.Application.DefaultGameCatalog.Create();

            businesses.Clear();
            foreach (var item in defaults.Businesses)
            {
                businesses.Add(new BusinessEntry
                {
                    id = item.Id,
                    name = item.Name,
                    baseCost = (float)item.BaseCost,
                    baseIncomePerTick = (float)item.BaseIncomePerTick,
                });
            }

            properties.Clear();
            foreach (var item in defaults.Properties)
            {
                properties.Add(new PropertyEntry
                {
                    id = item.Id,
                    name = item.Name,
                    purchaseCost = (float)item.PurchaseCost,
                    units = item.Units,
                    baseRentPerUnitPerDay = (float)item.BaseRentPerUnitPerDay,
                    maintenancePerDay = (float)item.MaintenancePerDay,
                });
            }

            loanProducts.Clear();
            foreach (var item in defaults.LoanProducts)
            {
                loanProducts.Add(new LoanProductEntry
                {
                    id = item.Id,
                    name = item.Name,
                    principal = (float)item.Principal,
                    apr = (float)item.Apr,
                    termDays = item.TermDays,
                    minimumReputation = (float)item.MinimumReputation,
                });
            }

            events.Clear();
            foreach (var item in defaults.Events)
            {
                events.Add(new EventEntry
                {
                    id = item.Id,
                    name = item.Name,
                    weight = (float)item.Weight,
                    demandMultiplier = (float)item.DemandMultiplier,
                    marketShockMultiplier = (float)item.MarketShockMultiplier,
                    durationDays = item.DurationDays,
                    reputationDelta = (float)item.ReputationDelta,
                });
            }

            marketAssets.Clear();
            foreach (var item in defaults.MarketAssets)
            {
                marketAssets.Add(new MarketAssetEntry
                {
                    assetId = item.AssetId,
                    name = item.Name,
                    assetType = item.AssetType,
                    price = (float)item.Price,
                    volatility = (float)item.Volatility,
                    trendBias = (float)item.TrendBias,
                });
            }
        }

        [Serializable]
        private class BusinessEntry
        {
            public string id = string.Empty;
            public string name = string.Empty;
            public float baseCost;
            public float baseIncomePerTick;
        }

        [Serializable]
        private class PropertyEntry
        {
            public string id = string.Empty;
            public string name = string.Empty;
            public float purchaseCost;
            public int units;
            public float baseRentPerUnitPerDay;
            public float maintenancePerDay;
        }

        [Serializable]
        private class LoanProductEntry
        {
            public string id = string.Empty;
            public string name = string.Empty;
            public float principal;
            public float apr;
            public int termDays;
            public float minimumReputation;
        }

        [Serializable]
        private class EventEntry
        {
            public string id = string.Empty;
            public string name = string.Empty;
            public float weight;
            public float demandMultiplier = 1.0f;
            public float marketShockMultiplier = 1.0f;
            public int durationDays = 1;
            public float reputationDelta;
        }

        [Serializable]
        private class MarketAssetEntry
        {
            public string assetId = string.Empty;
            public string name = string.Empty;
            public MarketAssetType assetType;
            public float price;
            public float volatility;
            public float trendBias;
        }
    }
}
