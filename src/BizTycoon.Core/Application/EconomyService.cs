#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using BizTycoon.Core.Abstractions;
using BizTycoon.Core.Domain;

namespace BizTycoon.Core.Application
{

public class EconomyService : IEconomyService
{
    private readonly SaveState _state;
    private readonly IEventService _eventService;
    private readonly IMarketService _marketService;
    private readonly IMarketSimulation? _marketSimulation;
    private readonly Dictionary<string, BusinessDefinition> _businesses;
    private readonly Dictionary<string, PropertyDefinition> _properties;
    private readonly Dictionary<string, LoanProductDefinition> _loanProducts;

    public EconomyService(
        SaveState state,
        GameCatalog catalog,
        IEventService eventService,
        IMarketService marketService)
    {
        _state = state;
        _eventService = eventService;
        _marketService = marketService;
        _marketSimulation = marketService as IMarketSimulation;

        _businesses = catalog.Businesses.ToDictionary(x => x.Id, x => x, StringComparer.OrdinalIgnoreCase);
        _properties = catalog.Properties.ToDictionary(x => x.Id, x => x, StringComparer.OrdinalIgnoreCase);
        _loanProducts = catalog.LoanProducts.ToDictionary(x => x.Id, x => x, StringComparer.OrdinalIgnoreCase);

        SeedSaveWithCatalog(catalog);
        RecalculateNetWorth();
    }

    public PurchaseResult BuyBusiness(string businessId)
    {
        if (!_businesses.TryGetValue(businessId, out var definition))
        {
            return new PurchaseResult { Success = false, Reason = "Unknown business." };
        }

        var stateBusiness = _state.Businesses.First(x => x.BusinessId.Equals(businessId, StringComparison.OrdinalIgnoreCase));
        if (stateBusiness.Owned)
        {
            return new PurchaseResult { Success = false, Reason = "Business already owned." };
        }

        var cost = definition.BaseCost;
        if (_state.Player.Cash < cost)
        {
            return new PurchaseResult { Success = false, Reason = "Insufficient cash." };
        }

        _state.Player.Cash -= cost;
        _state.Player.LifetimeExpenses += cost;
        stateBusiness.Owned = true;
        stateBusiness.Level = 1;
        RecalculateNetWorth();

        return new PurchaseResult
        {
            Success = true,
            AmountSpent = cost,
            NewLevel = stateBusiness.Level,
        };
    }

    public PurchaseResult UpgradeBusiness(string businessId)
    {
        if (!_businesses.TryGetValue(businessId, out var definition))
        {
            return new PurchaseResult { Success = false, Reason = "Unknown business." };
        }

        var business = _state.Businesses.First(x => x.BusinessId.Equals(businessId, StringComparison.OrdinalIgnoreCase));
        if (!business.Owned)
        {
            return new PurchaseResult { Success = false, Reason = "Business not owned." };
        }

        var cost = CalculateUpgradeCost(definition.BaseCost, business.Level);
        if (_state.Player.Cash < cost)
        {
            return new PurchaseResult { Success = false, Reason = "Insufficient cash." };
        }

        _state.Player.Cash -= cost;
        _state.Player.LifetimeExpenses += cost;
        business.Level += 1;
        RecalculateNetWorth();

        return new PurchaseResult
        {
            Success = true,
            AmountSpent = cost,
            NewLevel = business.Level,
        };
    }

    public PurchaseResult HireManager(string businessId)
    {
        if (!_businesses.TryGetValue(businessId, out var definition))
        {
            return new PurchaseResult { Success = false, Reason = "Unknown business." };
        }

        var business = _state.Businesses.First(x => x.BusinessId.Equals(businessId, StringComparison.OrdinalIgnoreCase));
        if (!business.Owned)
        {
            return new PurchaseResult { Success = false, Reason = "Business not owned." };
        }

        if (business.ManagerLevel >= 5)
        {
            return new PurchaseResult { Success = false, Reason = "Manager level cap reached." };
        }

        var cost = CalculateManagerHireCost(definition.BaseCost, business.ManagerLevel);
        if (_state.Player.Cash < cost)
        {
            return new PurchaseResult { Success = false, Reason = "Insufficient cash." };
        }

        _state.Player.Cash -= cost;
        _state.Player.LifetimeExpenses += cost;
        business.ManagerLevel += 1;
        business.StaffingEffect = EconomyMath.Clamp(1.0m + (business.ManagerLevel * 0.1m), 1.0m, 1.5m);

        RecalculateNetWorth();
        return new PurchaseResult
        {
            Success = true,
            AmountSpent = cost,
            NewLevel = business.ManagerLevel,
        };
    }

    public LoanResult TakeLoan(string loanProductId)
    {
        if (!_loanProducts.TryGetValue(loanProductId, out var definition))
        {
            return new LoanResult { Success = false, Reason = "Unknown loan product." };
        }

        if (_state.Reputation.Score < definition.MinimumReputation)
        {
            return new LoanResult { Success = false, Reason = "Reputation too low for this loan." };
        }

        var loan = new LoanState
        {
            LoanId = $"{loanProductId}_{_state.Player.CurrentDay}_{_state.Loans.Count + 1}",
            ProductId = definition.Id,
            Principal = definition.Principal,
            RemainingPrincipal = definition.Principal,
            Apr = definition.Apr,
            TermDays = definition.TermDays,
            DaysRemaining = definition.TermDays,
            DailyPayment = CalculateDailyPayment(definition.Principal, definition.Apr, definition.TermDays),
        };

        _state.Loans.Add(loan);
        _state.Player.Cash += loan.Principal;
        RecalculateNetWorth();

        return new LoanResult
        {
            Success = true,
            Loan = loan,
        };
    }

    public RepaymentResult RepayLoan(string loanId, decimal amount)
    {
        if (amount <= 0m)
        {
            return new RepaymentResult { Success = false, Reason = "Amount must be positive." };
        }

        var loan = _state.Loans.FirstOrDefault(x => x.LoanId.Equals(loanId, StringComparison.OrdinalIgnoreCase));
        if (loan is null)
        {
            return new RepaymentResult { Success = false, Reason = "Unknown loan." };
        }

        if (_state.Player.Cash <= 0m)
        {
            return new RepaymentResult { Success = false, Reason = "No available cash." };
        }

        var payment = Math.Min(amount, Math.Min(loan.RemainingPrincipal, _state.Player.Cash));
        loan.RemainingPrincipal -= payment;
        _state.Player.Cash -= payment;
        _state.Player.LifetimeExpenses += payment;

        if (loan.RemainingPrincipal <= 0.01m)
        {
            _state.Loans.Remove(loan);
        }

        RecalculateNetWorth();
        return new RepaymentResult
        {
            Success = true,
            AmountPaid = payment,
        };
    }

    public PurchaseResult BuyProperty(string propertyId)
    {
        if (!_properties.TryGetValue(propertyId, out var definition))
        {
            return new PurchaseResult { Success = false, Reason = "Unknown property." };
        }

        var stateProperty = _state.Properties.First(x => x.PropertyId.Equals(propertyId, StringComparison.OrdinalIgnoreCase));
        if (stateProperty.Owned)
        {
            return new PurchaseResult { Success = false, Reason = "Property already owned." };
        }

        if (_state.Player.Cash < definition.PurchaseCost)
        {
            return new PurchaseResult { Success = false, Reason = "Insufficient cash." };
        }

        _state.Player.Cash -= definition.PurchaseCost;
        _state.Player.LifetimeExpenses += definition.PurchaseCost;
        stateProperty.Owned = true;
        stateProperty.Level = 1;
        stateProperty.Units = definition.Units;
        stateProperty.RentPerUnit = definition.BaseRentPerUnitPerDay;
        stateProperty.MaintenancePerDay = definition.MaintenancePerDay;

        RecalculateNetWorth();
        return new PurchaseResult
        {
            Success = true,
            AmountSpent = definition.PurchaseCost,
            NewLevel = stateProperty.Level,
        };
    }

    public PurchaseResult UpgradeProperty(string propertyId)
    {
        if (!_properties.TryGetValue(propertyId, out var definition))
        {
            return new PurchaseResult { Success = false, Reason = "Unknown property." };
        }

        var stateProperty = _state.Properties.First(x => x.PropertyId.Equals(propertyId, StringComparison.OrdinalIgnoreCase));
        if (!stateProperty.Owned)
        {
            return new PurchaseResult { Success = false, Reason = "Property not owned." };
        }

        var cost = CalculateUpgradeCost(definition.PurchaseCost * 0.35m, stateProperty.Level);
        if (_state.Player.Cash < cost)
        {
            return new PurchaseResult { Success = false, Reason = "Insufficient cash." };
        }

        _state.Player.Cash -= cost;
        _state.Player.LifetimeExpenses += cost;
        stateProperty.Level += 1;
        stateProperty.RentPerUnit *= 1.06m;
        stateProperty.MaintenancePerDay *= 1.04m;
        stateProperty.Occupancy = EconomyMath.Clamp(stateProperty.Occupancy + 0.01m, GameConstants.MinOccupancy, GameConstants.MaxOccupancy);

        RecalculateNetWorth();
        return new PurchaseResult
        {
            Success = true,
            AmountSpent = cost,
            NewLevel = stateProperty.Level,
        };
    }

    public RecoveryResult AttemptEmergencyRecovery()
    {
        var totalLiquidated = 0m;
        foreach (var position in _state.Portfolio.ToList())
        {
            var quote = _marketService.GetQuotes().FirstOrDefault(x => x.AssetId.Equals(position.AssetId, StringComparison.OrdinalIgnoreCase));
            if (quote is null)
            {
                continue;
            }

            totalLiquidated += position.Units * quote.Price;
        }

        _state.Portfolio.Clear();

        foreach (var property in _state.Properties.Where(x => x.Owned))
        {
            if (!_properties.TryGetValue(property.PropertyId, out var definition))
            {
                continue;
            }

            totalLiquidated += definition.PurchaseCost * 0.60m;
            property.Owned = false;
            property.Level = 0;
        }

        _state.Player.Cash += totalLiquidated;
        _state.Reputation.Score = EconomyMath.Clamp(_state.Reputation.Score - 20m, 0m, 100m);

        if (_state.Player.Cash >= 0m)
        {
            _state.Economy.Bankrupt = false;
            _state.Player.ConsecutiveNegativeCashDays = 0;
            _state.Player.MissedLoanPayments = 0;
        }

        RecalculateNetWorth();
        return new RecoveryResult
        {
            Success = _state.Player.Cash >= 0m,
            Reason = _state.Player.Cash >= 0m ? "Recovery successful." : "Insufficient liquidation value.",
            LiquidatedAmount = totalLiquidated,
        };
    }

    public EconomySnapshot Tick(int seconds)
    {
        if (seconds <= 0)
        {
            return BuildSnapshot(0m, 0);
        }

        var simulatedSeconds = Math.Min(seconds, GameConstants.OfflineCapSeconds);
        decimal cumulativeCashflow = 0m;

        for (var i = 0; i < simulatedSeconds; i++)
        {
            _state.Economy.GlobalTick += 1;
            ProcessEventRoll();
            ApplyOneSecondEconomy(out var cashflow);
            cumulativeCashflow += cashflow;
            AdvanceClockByOneSecond();
            UpdateActiveEvents();
        }

        RecalculateNetWorth();
        _state.LastUtcUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var avgCashflow = simulatedSeconds > 0 ? cumulativeCashflow / simulatedSeconds : 0m;
        return BuildSnapshot(avgCashflow, simulatedSeconds);
    }

    public decimal GetUpgradeCost(string businessId)
    {
        var definition = _businesses[businessId];
        var business = _state.Businesses.First(x => x.BusinessId.Equals(businessId, StringComparison.OrdinalIgnoreCase));
        return CalculateUpgradeCost(definition.BaseCost, business.Level);
    }

    private static decimal CalculateUpgradeCost(decimal baseCost, int currentLevel)
    {
        return baseCost * EconomyMath.Pow(GameConstants.UpgradeGrowthFactor, currentLevel);
    }

    private void SeedSaveWithCatalog(GameCatalog catalog)
    {
        foreach (var business in catalog.Businesses)
        {
            if (_state.Businesses.Any(x => x.BusinessId.Equals(business.Id, StringComparison.OrdinalIgnoreCase)))
            {
                continue;
            }

            _state.Businesses.Add(new OwnedBusinessState
            {
                BusinessId = business.Id,
                Level = 0,
                ManagerLevel = 0,
                Owned = false,
                StaffingEffect = 1.0m,
            });
        }

        foreach (var property in catalog.Properties)
        {
            if (_state.Properties.Any(x => x.PropertyId.Equals(property.Id, StringComparison.OrdinalIgnoreCase)))
            {
                continue;
            }

            _state.Properties.Add(new PropertyState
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
    }

    private void ProcessEventRoll()
    {
        var debt = _state.Loans.Sum(x => x.RemainingPrincipal);
        var context = new GameContext
        {
            CurrentCycle = _state.Economy.CurrentCycle,
            CurrentDay = _state.Player.CurrentDay,
            DebtRatio = _state.Player.NetWorth <= 0m ? 1.0m : debt / _state.Player.NetWorth,
            Reputation = _state.Reputation.Score,
        };

        var events = _eventService.RollEvents(context, _state.Economy.GlobalTick);
        foreach (var gameEvent in events)
        {
            _state.Economy.ActiveEvents.Add(new ActiveEventState
            {
                EventId = gameEvent.EventId,
                Name = gameEvent.Name,
                DemandMultiplier = gameEvent.DemandMultiplier,
                MarketShockMultiplier = gameEvent.MarketShockMultiplier,
                RemainingSeconds = gameEvent.DurationSeconds,
            });

            _state.Reputation.Score = EconomyMath.Clamp(_state.Reputation.Score + gameEvent.ReputationDelta, 0m, 100m);
        }
    }

    private void UpdateActiveEvents()
    {
        for (var i = _state.Economy.ActiveEvents.Count - 1; i >= 0; i--)
        {
            _state.Economy.ActiveEvents[i].RemainingSeconds -= 1;
            if (_state.Economy.ActiveEvents[i].RemainingSeconds <= 0)
            {
                _state.Economy.ActiveEvents.RemoveAt(i);
            }
        }
    }

    private void ApplyOneSecondEconomy(out decimal cashflow)
    {
        var eventDemandMultiplier = GetEventDemandMultiplier();
        var eventMarketShock = GetEventMarketShockMultiplier();

        var businessIncome = 0m;
        foreach (var business in _state.Businesses.Where(x => x.Owned))
        {
            if (!_businesses.TryGetValue(business.BusinessId, out var definition))
            {
                continue;
            }

            var levelMultiplier = EconomyMath.Pow((decimal)business.Level, GameConstants.IncomeLevelExponent);
            var demandMultiplier = GetDemandMultiplier(business.StaffingEffect, eventDemandMultiplier);
            var income = definition.BaseIncomePerTick * levelMultiplier * demandMultiplier;

            if (_state.Economy.ProductivityBoostSecondsRemaining > 0)
            {
                income *= 1.20m;
            }

            businessIncome += income;
        }

        var propertyIncome = 0m;
        var propertyCosts = 0m;
        foreach (var property in _state.Properties.Where(x => x.Owned))
        {
            var levelMultiplier = EconomyMath.Pow(1.08m, property.Level);
            var occupancy = EconomyMath.Clamp(property.Occupancy, GameConstants.MinOccupancy, GameConstants.MaxOccupancy);
            var rentPerDay = property.Units * occupancy * property.RentPerUnit * levelMultiplier;
            propertyIncome += rentPerDay / GameConstants.InGameSecondsPerDay;
            propertyCosts += property.MaintenancePerDay / GameConstants.InGameSecondsPerDay;
        }

        var incomeTotal = businessIncome + propertyIncome;
        var expenseTotal = propertyCosts;
        cashflow = incomeTotal - expenseTotal;

        _state.Player.Cash += cashflow;
        _state.Economy.ProfitSinceLastTax += cashflow;

        if (incomeTotal > 0m)
        {
            _state.Player.LifetimeRevenue += incomeTotal;
        }

        if (expenseTotal > 0m)
        {
            _state.Player.LifetimeExpenses += expenseTotal;
        }

        if (_state.Economy.ProductivityBoostSecondsRemaining > 0)
        {
            _state.Economy.ProductivityBoostSecondsRemaining -= 1;
        }

        _marketSimulation?.Advance(1, _state.Economy.CurrentCycle, eventMarketShock);
    }

    private void AdvanceClockByOneSecond()
    {
        _state.Player.SecondsIntoDay += 1;
        if (_state.Player.SecondsIntoDay < GameConstants.InGameSecondsPerDay)
        {
            return;
        }

        _state.Player.SecondsIntoDay = 0;
        _state.Player.CurrentDay += 1;
        ProcessNewDay();
    }

    private void ProcessNewDay()
    {
        UpdateCycle();
        ProcessLoanPayments();
        ProcessTaxDay();
        UpdateBankruptcyState();
        UpdateGoals();
    }

    private void UpdateCycle()
    {
        _state.Economy.DaysInCurrentCycle += 1;
        var duration = GetCycleDuration(_state.Economy.CurrentCycle);
        if (_state.Economy.DaysInCurrentCycle < duration)
        {
            return;
        }

        _state.Economy.DaysInCurrentCycle = 0;
        switch (_state.Economy.CurrentCycle)
        {
            case EconomyCycle.Stable:
                _state.Economy.CurrentCycle = EconomyCycle.Boom;
                break;
            case EconomyCycle.Boom:
                _state.Economy.CurrentCycle = EconomyCycle.Slowdown;
                break;
            case EconomyCycle.Slowdown:
                _state.Economy.CurrentCycle = EconomyCycle.Recession;
                break;
            default:
                _state.Economy.CurrentCycle = EconomyCycle.Stable;
                break;
        }
    }

    private static int GetCycleDuration(EconomyCycle cycle)
    {
        switch (cycle)
        {
            case EconomyCycle.Boom:
                return 12;
            case EconomyCycle.Slowdown:
                return 10;
            case EconomyCycle.Recession:
                return 8;
            default:
                return 20;
        }
    }

    private void ProcessLoanPayments()
    {
        var paidOff = new List<LoanState>();
        foreach (var loan in _state.Loans)
        {
            var interestToday = loan.RemainingPrincipal * (loan.Apr / 365m);
            var due = Math.Min(loan.RemainingPrincipal + interestToday, loan.DailyPayment);
            if (_state.Player.Cash >= due)
            {
                _state.Player.Cash -= due;
                _state.Player.LifetimeExpenses += due;
                var principalPayment = Math.Max(0m, due - interestToday);
                loan.RemainingPrincipal = Math.Max(0m, loan.RemainingPrincipal - principalPayment);
            }
            else
            {
                loan.Defaulted = true;
                _state.Player.MissedLoanPayments += 1;
                _state.Reputation.Score = EconomyMath.Clamp(_state.Reputation.Score - 3m, 0m, 100m);
            }

            loan.DaysRemaining -= 1;
            if (loan.RemainingPrincipal <= 0.01m || loan.DaysRemaining <= 0)
            {
                paidOff.Add(loan);
            }
        }

        foreach (var loan in paidOff)
        {
            _state.Loans.Remove(loan);
        }
    }

    private void ProcessTaxDay()
    {
        if (_state.Player.CurrentDay == 0 || _state.Player.CurrentDay % 7 != 0)
        {
            return;
        }

        var taxableProfit = _state.Economy.ProfitSinceLastTax;
        var tax = Math.Max(0m, (taxableProfit * GameConstants.WeeklyTaxRate) - _state.Economy.TaxDeductions);
        _state.Economy.ProfitSinceLastTax = 0m;
        _state.Economy.TaxDeductions = 0m;
        if (tax <= 0m)
        {
            return;
        }

        _state.Player.Cash -= tax;
        _state.Player.LifetimeExpenses += tax;
    }

    private void UpdateBankruptcyState()
    {
        if (_state.Player.Cash < 0m)
        {
            _state.Player.ConsecutiveNegativeCashDays += 1;
        }
        else
        {
            _state.Player.ConsecutiveNegativeCashDays = 0;
        }

        _state.Economy.Bankrupt =
            _state.Player.ConsecutiveNegativeCashDays >= 3 ||
            _state.Player.MissedLoanPayments >= 3;
    }

    private void UpdateGoals()
    {
        if (!_state.Goals.FirstMillionReached && _state.Player.NetWorth >= 1_000_000m)
        {
            _state.Goals.FirstMillionReached = true;
            _state.Reputation.Score = EconomyMath.Clamp(_state.Reputation.Score + 5m, 0m, 100m);
        }

        if (!_state.Goals.BillionaireReached && _state.Player.NetWorth >= 1_000_000_000m)
        {
            _state.Goals.BillionaireReached = true;
            _state.Reputation.Score = EconomyMath.Clamp(_state.Reputation.Score + 10m, 0m, 100m);
        }
    }

    private decimal GetDemandMultiplier(decimal staffingEffect, decimal eventDemandMultiplier)
    {
        var cycleMultiplier = GetCycleDemandMultiplier(_state.Economy.CurrentCycle);
        var reputationMultiplier = 0.50m + (_state.Reputation.Score / 100m);
        return cycleMultiplier * reputationMultiplier * eventDemandMultiplier * staffingEffect;
    }

    private static decimal GetCycleDemandMultiplier(EconomyCycle cycle)
    {
        switch (cycle)
        {
            case EconomyCycle.Boom:
                return 1.20m;
            case EconomyCycle.Slowdown:
                return 0.90m;
            case EconomyCycle.Recession:
                return 0.75m;
            default:
                return 1.00m;
        }
    }

    private decimal GetEventDemandMultiplier()
    {
        var result = 1.0m;
        foreach (var activeEvent in _state.Economy.ActiveEvents)
        {
            result *= activeEvent.DemandMultiplier;
        }

        return result;
    }

    private decimal GetEventMarketShockMultiplier()
    {
        var result = 1.0m;
        foreach (var activeEvent in _state.Economy.ActiveEvents)
        {
            result *= activeEvent.MarketShockMultiplier;
        }

        return result;
    }

    private void RecalculateNetWorth()
    {
        var marketWorth = 0m;
        var quotes = _marketService.GetQuotes().ToDictionary(x => x.AssetId, x => x.Price, StringComparer.OrdinalIgnoreCase);
        foreach (var position in _state.Portfolio)
        {
            if (quotes.TryGetValue(position.AssetId, out var price))
            {
                marketWorth += position.Units * price;
            }
        }

        var businessWorth = 0m;
        foreach (var business in _state.Businesses.Where(x => x.Owned))
        {
            if (_businesses.TryGetValue(business.BusinessId, out var definition))
            {
                businessWorth += definition.BaseCost * Math.Max(1, business.Level) * 1.70m;
            }
        }

        var propertyWorth = 0m;
        foreach (var property in _state.Properties.Where(x => x.Owned))
        {
            if (_properties.TryGetValue(property.PropertyId, out var definition))
            {
                propertyWorth += definition.PurchaseCost * EconomyMath.Pow(1.10m, property.Level);
            }
        }

        var liabilities = _state.Loans.Sum(x => x.RemainingPrincipal);
        _state.Player.NetWorth = _state.Player.Cash + marketWorth + businessWorth + propertyWorth - liabilities;
    }

    private static decimal CalculateDailyPayment(decimal principal, decimal apr, int termDays)
    {
        if (termDays <= 0)
        {
            return principal;
        }

        var dailyRate = apr / 365m;
        if (dailyRate <= 0m)
        {
            return principal / termDays;
        }

        var onePlusRatePowN = EconomyMath.Pow(1m + dailyRate, termDays);
        var numerator = principal * dailyRate * onePlusRatePowN;
        var denominator = onePlusRatePowN - 1m;
        if (denominator <= 0m)
        {
            return principal / termDays;
        }

        return numerator / denominator;
    }

    private static decimal CalculateManagerHireCost(decimal businessBaseCost, int currentManagerLevel)
    {
        return (businessBaseCost * 0.20m) * EconomyMath.Pow(1.25m, currentManagerLevel);
    }

    private EconomySnapshot BuildSnapshot(decimal cashflowPerSecond, int secondsSimulated)
    {
        return new EconomySnapshot
        {
            SecondsSimulated = secondsSimulated,
            Cash = _state.Player.Cash,
            NetWorth = _state.Player.NetWorth,
            CashflowPerSecond = cashflowPerSecond,
            CurrentCycle = _state.Economy.CurrentCycle,
            Reputation = _state.Reputation.Score,
            IsBankrupt = _state.Economy.Bankrupt,
            CurrentDay = _state.Player.CurrentDay,
            ActiveEvents = _state.Economy.ActiveEvents
                .Select(x => new GameEvent
                {
                    EventId = x.EventId,
                    Name = x.Name,
                    DemandMultiplier = x.DemandMultiplier,
                    MarketShockMultiplier = x.MarketShockMultiplier,
                    DurationSeconds = x.RemainingSeconds,
                })
                .ToList(),
        };
    }
}
}



