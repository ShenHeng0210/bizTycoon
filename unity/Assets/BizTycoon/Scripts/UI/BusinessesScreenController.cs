using System.Linq;
using BizTycoon.Core.Domain;
using UnityEngine;
using UnityEngine.UI;

namespace BizTycoon.Unity.UI
{
    public class BusinessesScreenController : ScreenBase
    {
        [SerializeField] private Text summaryText;
        [SerializeField] private string selectedBusinessId = "restaurant";

        protected override void OnSnapshotUpdated(EconomySnapshot snapshot)
        {
            var owned = Controller.SaveState.Businesses.Count(x => x.Owned);
            var total = Controller.SaveState.Businesses.Count;
            SetText(summaryText, $"Businesses: {owned}/{total} owned");
        }

        public void SelectBusiness(string businessId)
        {
            selectedBusinessId = businessId;
        }

        public void OnBuySelectedBusiness()
        {
            Controller.BuyBusiness(selectedBusinessId);
        }

        public void OnUpgradeSelectedBusiness()
        {
            Controller.UpgradeBusiness(selectedBusinessId);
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

