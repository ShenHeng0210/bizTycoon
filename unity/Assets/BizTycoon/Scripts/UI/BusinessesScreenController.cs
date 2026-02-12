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
            var managerLevels = Controller.SaveState.Businesses.Where(x => x.Owned).Sum(x => x.ManagerLevel);
            SetText(summaryText, $"Businesses: {owned}/{total} owned | Managers: {managerLevels}");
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

        public void OnHireManagerForSelectedBusiness()
        {
            Controller.HireManager(selectedBusinessId);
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
