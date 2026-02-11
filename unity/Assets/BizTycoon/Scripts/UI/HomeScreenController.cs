using BizTycoon.Core.Domain;
using UnityEngine;
using UnityEngine.UI;

namespace BizTycoon.Unity.UI
{
    public class HomeScreenController : ScreenBase
    {
        [SerializeField] private Text cashText;
        [SerializeField] private Text netWorthText;
        [SerializeField] private Text cashflowText;
        [SerializeField] private Text cycleText;
        [SerializeField] private Text dayText;
        [SerializeField] private Text reputationText;
        [SerializeField] private Text riskText;

        protected override void OnSnapshotUpdated(EconomySnapshot snapshot)
        {
            if (snapshot == null)
            {
                return;
            }

            SetText(cashText, $"Cash: {UiFormat.Money(snapshot.Cash)}");
            SetText(netWorthText, $"Net Worth: {UiFormat.Money(snapshot.NetWorth)}");
            SetText(cashflowText, $"Cashflow/s: {UiFormat.Money(snapshot.CashflowPerSecond)}");
            SetText(cycleText, $"Cycle: {snapshot.CurrentCycle}");
            SetText(dayText, $"Day: {snapshot.CurrentDay}");
            SetText(reputationText, $"Reputation: {snapshot.Reputation:0.0}");
            SetText(riskText, snapshot.IsBankrupt ? "Risk: BANKRUPT" : "Risk: Stable");
        }

        public void OnWatchProductivityAd()
        {
            Controller.WatchRewardedAd(RewardedRewardType.ProductivityBoost);
        }

        public void OnWatchCashAd()
        {
            Controller.WatchRewardedAd(RewardedRewardType.CashInjection);
        }

        public void OnEmergencyRecovery()
        {
            Controller.AttemptEmergencyRecovery();
        }

        private static void SetText(Text label, string value)
        {
            if (label != null)
            {
                label.text = value;
            }
        }
    }
}

