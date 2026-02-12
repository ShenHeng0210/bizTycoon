# BizTycoon Core Prototype

This repository now contains a Unity-ready simulation core for a realistic mobile business tycoon game.

## Implemented Systems
- Businesses: buy and upgrade with exponential costs and scaling income.
- Staff managers: hire up to level 5 per business to improve staffing effect and demand-driven income.
- Properties: occupancy-based rent with maintenance costs.
- Market: stock/crypto-like assets with volatility and cycle-sensitive drift.
- Economy cycles: Stable, Boom, Slowdown, Recession with locked durations.
- Finance: two loan products, daily repayments, missed-payment penalties.
- Taxation: weekly tax with deductions and taxable-profit tracking.
- Reputation: bounded score that affects demand multiplier and loan eligibility.
- Events: weighted random macro/company events with temporary multipliers.
- Goals: first-million and billionaire milestones.
- Offline progression: deterministic tick simulation with 8-hour cap.
- Persistence: versioned JSON save with integrity hash validation.
- Monetization foundation: rewarded-ad cap and purchase entitlement state.
- Analytics foundation: buffered event tracking interface.

## Project Layout
- `src/BizTycoon.Core`
- `tests/BizTycoon.Core.Tests`

## Run Tests
```bash
dotnet test BizTycoon.sln
```

## Unity Integration Notes
- Keep `BizTycoon.Core` as a pure gameplay/domain assembly.
- Add a Unity presentation layer (UI scenes, view-model bindings, mobile input).
- Replace `BufferedAnalyticsService` and `MonetizationService` adapters with Unity Analytics, Mediation, and IAP providers.
- Store save file path under `Application.persistentDataPath` when running in Unity player builds.
