#nullable enable

using System.Collections.Generic;

namespace BizTycoon.Core.Domain
{

public class EconomySnapshot
{
    public int SecondsSimulated { get; set; }
    public decimal Cash { get; set; }
    public decimal NetWorth { get; set; }
    public decimal CashflowPerSecond { get; set; }
    public EconomyCycle CurrentCycle { get; set; }
    public decimal Reputation { get; set; }
    public bool IsBankrupt { get; set; }
    public int CurrentDay { get; set; }
    public IReadOnlyList<GameEvent> ActiveEvents { get; set; } = new List<GameEvent>();
}

public class PurchaseResult
{
    public bool Success { get; set; }
    public string Reason { get; set; } = string.Empty;
    public decimal AmountSpent { get; set; }
    public int NewLevel { get; set; }
}

public class LoanResult
{
    public bool Success { get; set; }
    public string Reason { get; set; } = string.Empty;
    public LoanState? Loan { get; set; }
}

public class RepaymentResult
{
    public bool Success { get; set; }
    public string Reason { get; set; } = string.Empty;
    public decimal AmountPaid { get; set; }
}

public class TradeResult
{
    public bool Success { get; set; }
    public string Reason { get; set; } = string.Empty;
    public decimal Notional { get; set; }
    public decimal Units { get; set; }
    public decimal Price { get; set; }
}

public class SaveValidationResult
{
    public bool IsValid { get; set; }
    public string Message { get; set; } = string.Empty;
}

public class RecoveryResult
{
    public bool Success { get; set; }
    public string Reason { get; set; } = string.Empty;
    public decimal LiquidatedAmount { get; set; }
}

public class RewardedAdResult
{
    public bool Success { get; set; }
    public string Reason { get; set; } = string.Empty;
    public int AdsRemainingToday { get; set; }
}

public class PurchaseEntitlementResult
{
    public bool Success { get; set; }
    public string Reason { get; set; } = string.Empty;
}
}



