using System.Linq;
using BizTycoon.Core.Domain;
using UnityEngine;
using UnityEngine.UI;

namespace BizTycoon.Unity.UI
{
    public class PropertyScreenController : ScreenBase
    {
        [SerializeField] private Text summaryText;
        [SerializeField] private string selectedPropertyId = "suburban_apartment";

        protected override void OnSnapshotUpdated(EconomySnapshot snapshot)
        {
            var ownedProperties = Controller.SaveState.Properties.Count(x => x.Owned);
            var occupiedUnits = Controller.SaveState.Properties
                .Where(x => x.Owned)
                .Sum(x => (int)(x.Units * x.Occupancy));
            SetText(summaryText, $"Properties: {ownedProperties} | Occupied Units: {occupiedUnits}");
        }

        public void SelectProperty(string propertyId)
        {
            selectedPropertyId = propertyId;
        }

        public void OnBuySelectedProperty()
        {
            Controller.BuyProperty(selectedPropertyId);
        }

        public void OnUpgradeSelectedProperty()
        {
            Controller.UpgradeProperty(selectedPropertyId);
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

