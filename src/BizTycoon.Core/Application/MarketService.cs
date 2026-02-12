#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using BizTycoon.Core.Abstractions;
using BizTycoon.Core.Domain;

namespace BizTycoon.Core.Application
{

public interface IMarketSimulation
{
    void Advance(int seconds, EconomyCycle cycle, decimal eventShockMultiplier);
}

public class MarketService : IMarketService, IMarketSimulation
{
    private readonly SaveState _state;
    private readonly Dictionary<string, MarketAssetState> _assetMap;
    private readonly Random _random;

    public MarketService(SaveState state, IReadOnlyList<MarketAssetState> marketAssets, int seed = 3407)
    {
        _state = state;
        _assetMap = new Dictionary<string, MarketAssetState>(StringComparer.OrdinalIgnoreCase);
        _random = new Random(seed);

        if (_state.Economy.Market.Count == 0)
        {
            foreach (var asset in marketAssets)
            {
                _state.Economy.Market.Add(new MarketAssetState
                {
                    AssetId = asset.AssetId,
                    Name = asset.Name,
                    AssetType = asset.AssetType,
                    Price = asset.Price,
                    Volatility = asset.Volatility,
                    TrendBias = asset.TrendBias,
                });
            }
        }

        foreach (var asset in _state.Economy.Market)
        {
            _assetMap[asset.AssetId] = asset;
        }
    }

    public IReadOnlyList<MarketAssetQuote> GetQuotes()
    {
        var quotes = new List<MarketAssetQuote>(_assetMap.Count);
        foreach (var asset in _assetMap.Values)
        {
            quotes.Add(new MarketAssetQuote
            {
                AssetId = asset.AssetId,
                Price = asset.Price,
                Volatility = asset.Volatility,
            });
        }

        return quotes;
    }

    public TradeResult BuyAsset(string assetId, decimal amount)
    {
        if (!_assetMap.TryGetValue(assetId, out var asset))
        {
            return new TradeResult { Success = false, Reason = "Unknown asset." };
        }

        if (amount <= 0m)
        {
            return new TradeResult { Success = false, Reason = "Amount must be positive." };
        }

        if (_state.Player.Cash < amount)
        {
            return new TradeResult { Success = false, Reason = "Insufficient cash." };
        }

        var units = amount / asset.Price;
        var position = _state.Portfolio.FirstOrDefault(x => x.AssetId.Equals(asset.AssetId, StringComparison.OrdinalIgnoreCase));
        if (position is null)
        {
            position = new PortfolioPosition
            {
                AssetId = asset.AssetId,
                Units = units,
                AveragePrice = asset.Price,
            };
            _state.Portfolio.Add(position);
        }
        else
        {
            var oldNotional = position.Units * position.AveragePrice;
            var newNotional = units * asset.Price;
            position.Units += units;
            if (position.Units > 0m)
            {
                position.AveragePrice = (oldNotional + newNotional) / position.Units;
            }
        }

        _state.Player.Cash -= amount;
        _state.Player.LifetimeExpenses += amount;
        return new TradeResult
        {
            Success = true,
            Notional = amount,
            Units = units,
            Price = asset.Price,
        };
    }

    public TradeResult SellAsset(string assetId, decimal amount)
    {
        if (!_assetMap.TryGetValue(assetId, out var asset))
        {
            return new TradeResult { Success = false, Reason = "Unknown asset." };
        }

        if (amount <= 0m)
        {
            return new TradeResult { Success = false, Reason = "Amount must be positive." };
        }

        var position = _state.Portfolio.FirstOrDefault(x => x.AssetId.Equals(asset.AssetId, StringComparison.OrdinalIgnoreCase));
        if (position is null || position.Units <= 0m)
        {
            return new TradeResult { Success = false, Reason = "No position to sell." };
        }

        var requestedUnits = amount / asset.Price;
        var soldUnits = Math.Min(position.Units, requestedUnits);
        var notional = soldUnits * asset.Price;

        position.Units -= soldUnits;
        if (position.Units <= 0m)
        {
            _state.Portfolio.Remove(position);
        }

        _state.Player.Cash += notional;
        _state.Player.LifetimeRevenue += notional;

        return new TradeResult
        {
            Success = true,
            Notional = notional,
            Units = soldUnits,
            Price = asset.Price,
        };
    }

    public void Advance(int seconds, EconomyCycle cycle, decimal eventShockMultiplier)
    {
        if (seconds <= 0)
        {
            return;
        }

        var normalizedShock = EconomyMath.Clamp(eventShockMultiplier, 0.70m, 1.30m);
        for (var i = 0; i < seconds; i++)
        {
            foreach (var asset in _assetMap.Values)
            {
                var cycleDrift = GetCycleDrift(cycle);
                var noise = ((decimal)_random.NextDouble() - 0.5m) * 2m;
                var deltaPct = cycleDrift + asset.TrendBias + (noise * asset.Volatility);
                deltaPct *= normalizedShock;
                deltaPct = EconomyMath.Clamp(deltaPct, -0.15m, 0.15m);
                var nextPrice = asset.Price * (1m + deltaPct);
                asset.Price = EconomyMath.Clamp(nextPrice, 0.10m, 10_000_000m);
            }
        }
    }

    private static decimal GetCycleDrift(EconomyCycle cycle)
    {
        switch (cycle)
        {
            case EconomyCycle.Boom:
                return 0.0008m;
            case EconomyCycle.Slowdown:
                return -0.0005m;
            case EconomyCycle.Recession:
                return -0.0012m;
            default:
                return 0.0002m;
        }
    }
}
}



