# Scene Setup And Button Wiring

This is a first-pass wiring map for a single portrait scene named `Game`.

## Recommended Hierarchy
```text
GameScene
|- Systems
|  |- GameController (BizTycoonGameController)
|  |- ScreenRouter (ScreenRouter)
|- Canvas
|  |- TopBar (cash/net worth/day labels)
|  |- Tabs
|  |  |- HomeTabButton
|  |  |- BusinessesTabButton
|  |  |- PropertyTabButton
|  |  |- MarketTabButton
|  |  |- FinanceTabButton
|  |  |- GoalsTabButton
|  |  |- SettingsTabButton
|  |- Screens
|  |  |- HomeScreenRoot (HomeScreenController)
|  |  |- BusinessesScreenRoot (BusinessesScreenController)
|  |  |- PropertyScreenRoot (PropertyScreenController)
|  |  |- MarketScreenRoot (MarketScreenController)
|  |  |- FinanceScreenRoot (FinanceScreenController)
|  |  |- GoalsScreenRoot (GoalsScreenController)
|  |  |- SettingsScreenRoot (SettingsScreenController)
```

## `BizTycoonGameController` Inspector Wiring
1. Assign `catalogAsset`.
2. Add all screen controller components to `screens` list.
3. Keep `autoSave=true` and `autoSaveIntervalSeconds=30`.

## `ScreenRouter` Routes
Add `routes` entries:
1. `home` -> `HomeScreenRoot`
2. `businesses` -> `BusinessesScreenRoot`
3. `property` -> `PropertyScreenRoot`
4. `market` -> `MarketScreenRoot`
5. `finance` -> `FinanceScreenRoot`
6. `goals` -> `GoalsScreenRoot`
7. `settings` -> `SettingsScreenRoot`

Set `defaultScreen=home`.

## Tab Button `OnClick` Bindings
All tab buttons call `ScreenRouter.Show(string id)`:
1. Home -> `home`
2. Businesses -> `businesses`
3. Property -> `property`
4. Market -> `market`
5. Finance -> `finance`
6. Goals -> `goals`
7. Settings -> `settings`

## Screen Action Button Bindings

### Home (`HomeScreenController`)
1. Watch Productivity Ad -> `OnWatchProductivityAd()`
2. Watch Cash Ad -> `OnWatchCashAd()`
3. Emergency Recovery -> `OnEmergencyRecovery()`

### Businesses (`BusinessesScreenController`)
1. Buy Selected Business -> `OnBuySelectedBusiness()`
2. Upgrade Selected Business -> `OnUpgradeSelectedBusiness()`
3. Hire Manager -> `OnHireManagerForSelectedBusiness()`
4. Optional dropdown/toggles call `SelectBusiness(string businessId)`

### Property (`PropertyScreenController`)
1. Buy Selected Property -> `OnBuySelectedProperty()`
2. Upgrade Selected Property -> `OnUpgradeSelectedProperty()`
3. Optional dropdown/toggles call `SelectProperty(string propertyId)`

### Market (`MarketScreenController`)
1. Buy -> `OnBuySelectedAsset()`
2. Sell -> `OnSellSelectedAsset()`
3. Optional dropdown/toggles call `SelectAsset(string assetId)`
4. Trade amount slider/input -> `SetTradeAmount(float amount)`

### Finance (`FinanceScreenController`)
1. Take Loan -> `OnTakeLoan()`
2. Repay Loan -> `OnRepayLoan()`
3. Loan product selector -> `SelectLoanProduct(string loanProductId)`
4. Active loan selector -> `SelectLoan(string loanId)`
5. Repayment slider/input -> `SetRepaymentAmount(float amount)`

### Settings (`SettingsScreenController`)
1. Manual Save -> `OnManualSave()`

## Initial Selectors (Suggested Defaults)
1. Businesses selected id: `restaurant`
2. Property selected id: `suburban_apartment`
3. Market selected id: `gbi`
4. Finance loan product id: `short_loan`

