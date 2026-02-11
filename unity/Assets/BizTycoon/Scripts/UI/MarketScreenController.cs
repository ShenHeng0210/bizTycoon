using System.Linq;
using BizTycoon.Core.Domain;
using UnityEngine;
using UnityEngine.UI;

namespace BizTycoon.Unity.UI
{
    public class MarketScreenController : ScreenBase
    {
        [SerializeField] private Text summaryText;
        [SerializeField] private string selectedAssetId = "gbi";
        [SerializeField] private float tradeAmount = 1000f;

        protected override void OnSnapshotUpdated(EconomySnapshot snapshot)
        {
            var quoteCount = Controller.GetMarketQuotes().Count;
            var positions = Controller.SaveState.Portfolio.Count;
            SetText(summaryText, $"Assets: {quoteCount} | Positions: {positions}");
        }

        public void SelectAsset(string assetId)
        {
            selectedAssetId = assetId;
        }

        public void SetTradeAmount(float amount)
        {
            tradeAmount = Mathf.Max(0f, amount);
        }

        public void OnBuySelectedAsset()
        {
            Controller.BuyAsset(selectedAssetId, (decimal)tradeAmount);
        }

        public void OnSellSelectedAsset()
        {
            Controller.SellAsset(selectedAssetId, (decimal)tradeAmount);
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

