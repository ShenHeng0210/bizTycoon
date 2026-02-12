#nullable enable

using System;
using System.Collections.Generic;
using System.IO;
using BizTycoon.Core.Abstractions;
using BizTycoon.Core.Domain;
using BizTycoon.Core.Infrastructure;

namespace BizTycoon.Core.Application
{

public class GameRuntime
{
    public SaveState SaveState { get; set; } = new SaveState();
    public GameCatalog Catalog { get; set; } = new GameCatalog();
    public ISaveService SaveService { get; set; } = null!;
    public IEconomyService EconomyService { get; set; } = null!;
    public IMarketService MarketService { get; set; } = null!;
    public IEventService EventService { get; set; } = null!;
    public IMonetizationService MonetizationService { get; set; } = null!;
    public IAnalyticsService AnalyticsService { get; set; } = null!;
}

public static class GameBootstrap
{
    public static GameRuntime CreateDefault(string? saveFilePath = null, int seed = 1337)
    {
        var path = saveFilePath ?? Path.Combine(Environment.CurrentDirectory, "savegame.json");
        var saveService = new JsonSaveService(path);
        var state = saveService.Load();
        var catalog = DefaultGameCatalog.Create();

        var eventService = new EventService(catalog.Events, seed);
        var marketService = new MarketService(state, catalog.MarketAssets, seed + 101);
        var economyService = new EconomyService(state, catalog, eventService, marketService);
        var monetizationService = new MonetizationService(state);
        var analyticsService = new BufferedAnalyticsService();

        return new GameRuntime
        {
            SaveState = state,
            Catalog = catalog,
            SaveService = saveService,
            EconomyService = economyService,
            MarketService = marketService,
            EventService = eventService,
            MonetizationService = monetizationService,
            AnalyticsService = analyticsService,
        };
    }

    public static SaveState CreateInitialState(GameCatalog catalog)
    {
        var state = new SaveState
        {
            Version = GameConstants.SaveVersion,
            LastUtcUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
        };

        foreach (var business in catalog.Businesses)
        {
            state.Businesses.Add(new OwnedBusinessState
            {
                BusinessId = business.Id,
                Owned = false,
                Level = 0,
                ManagerLevel = 0,
                StaffingEffect = 1.0m,
            });
        }

        foreach (var property in catalog.Properties)
        {
            state.Properties.Add(new PropertyState
            {
                PropertyId = property.Id,
                Owned = false,
                Level = 0,
                Units = property.Units,
                Occupancy = 0.60m,
                RentPerUnit = property.BaseRentPerUnitPerDay,
                MaintenancePerDay = property.MaintenancePerDay,
            });
        }

        foreach (var asset in catalog.MarketAssets)
        {
            state.Economy.Market.Add(new MarketAssetState
            {
                AssetId = asset.AssetId,
                Name = asset.Name,
                AssetType = asset.AssetType,
                Price = asset.Price,
                Volatility = asset.Volatility,
                TrendBias = asset.TrendBias,
            });
        }

        return state;
    }
}
}



