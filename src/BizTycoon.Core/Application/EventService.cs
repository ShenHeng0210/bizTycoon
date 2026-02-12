#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using BizTycoon.Core.Abstractions;
using BizTycoon.Core.Domain;

namespace BizTycoon.Core.Application
{

public class EventService : IEventService
{
    private readonly IReadOnlyList<EventDefinition> _eventDefinitions;
    private readonly Random _random;

    public EventService(IReadOnlyList<EventDefinition> eventDefinitions, int seed = 1337)
    {
        _eventDefinitions = eventDefinitions;
        _random = new Random(seed);
    }

    public IReadOnlyList<GameEvent> RollEvents(GameContext context, int tickCount)
    {
        if (_eventDefinitions.Count == 0 || tickCount % 120 != 0)
        {
            return Array.Empty<GameEvent>();
        }

        var baseChance = 0.08m;
        if (context.CurrentCycle == EconomyCycle.Recession)
        {
            baseChance += 0.04m;
        }
        else if (context.CurrentCycle == EconomyCycle.Boom)
        {
            baseChance += 0.02m;
        }

        if (context.DebtRatio > 0.8m)
        {
            baseChance += 0.03m;
        }

        if (ToDecimal(_random.NextDouble()) > baseChance)
        {
            return Array.Empty<GameEvent>();
        }

        var weighted = ApplyContextWeights(context);
        var selected = SelectByWeight(weighted);
        if (selected is null)
        {
            return Array.Empty<GameEvent>();
        }

        return new[]
        {
            new GameEvent
            {
                EventId = selected.Id,
                Name = selected.Name,
                DemandMultiplier = selected.DemandMultiplier,
                DurationSeconds = selected.DurationDays * GameConstants.InGameSecondsPerDay,
                MarketShockMultiplier = selected.MarketShockMultiplier,
                ReputationDelta = selected.ReputationDelta,
            },
        };
    }

    private static decimal ToDecimal(double value)
    {
        return (decimal)value;
    }

    private List<EventDefinition> ApplyContextWeights(GameContext context)
    {
        var weighted = new List<EventDefinition>(_eventDefinitions.Count);
        foreach (var definition in _eventDefinitions)
        {
            var clone = new EventDefinition
            {
                Id = definition.Id,
                Name = definition.Name,
                DemandMultiplier = definition.DemandMultiplier,
                DurationDays = definition.DurationDays,
                MarketShockMultiplier = definition.MarketShockMultiplier,
                ReputationDelta = definition.ReputationDelta,
                Weight = definition.Weight,
            };

            if (context.CurrentCycle == EconomyCycle.Recession && clone.DemandMultiplier < 1.0m)
            {
                clone.Weight *= 1.25m;
            }

            if (context.CurrentCycle == EconomyCycle.Boom && clone.DemandMultiplier > 1.0m)
            {
                clone.Weight *= 1.20m;
            }

            if (context.Reputation < 40m && clone.ReputationDelta < 0m)
            {
                clone.Weight *= 1.15m;
            }

            weighted.Add(clone);
        }

        return weighted;
    }

    private EventDefinition? SelectByWeight(IReadOnlyList<EventDefinition> weightedDefinitions)
    {
        var total = weightedDefinitions.Sum(x => x.Weight);
        if (total <= 0m)
        {
            return null;
        }

        var roll = ToDecimal(_random.NextDouble()) * total;
        var cursor = 0m;

        foreach (var definition in weightedDefinitions)
        {
            cursor += definition.Weight;
            if (roll <= cursor)
            {
                return definition;
            }
        }

        return weightedDefinitions[weightedDefinitions.Count - 1];
    }
}
}



