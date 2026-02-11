using BizTycoon.Core.Domain;
using UnityEngine;
using UnityEngine.UI;

namespace BizTycoon.Unity.UI
{
    public class SettingsScreenController : ScreenBase
    {
        [SerializeField] private Text saveInfoText;

        protected override void OnSnapshotUpdated(EconomySnapshot snapshot)
        {
            var unix = Controller.SaveState.LastUtcUnix;
            SetText(saveInfoText, $"Save Stamp: {unix} | Version: {Controller.SaveState.Version}");
        }

        public void OnManualSave()
        {
            Controller.Save();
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

