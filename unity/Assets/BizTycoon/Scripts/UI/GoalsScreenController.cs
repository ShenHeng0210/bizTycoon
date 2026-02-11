using BizTycoon.Core.Domain;
using UnityEngine;
using UnityEngine.UI;

namespace BizTycoon.Unity.UI
{
    public class GoalsScreenController : ScreenBase
    {
        [SerializeField] private Text summaryText;

        protected override void OnSnapshotUpdated(EconomySnapshot snapshot)
        {
            var goals = Controller.SaveState.Goals;
            var firstMillion = goals.FirstMillionReached ? "Done" : "Pending";
            var billionaire = goals.BillionaireReached ? "Done" : "Pending";
            SetText(summaryText, $"First Million: {firstMillion} | Billionaire: {billionaire}");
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

