using BizTycoon.Core.Domain;
using BizTycoon.Unity.Bootstrap;
using UnityEngine;

namespace BizTycoon.Unity.UI
{
    public abstract class ScreenBase : MonoBehaviour
    {
        protected BizTycoonGameController Controller { get; private set; }

        public virtual void Initialize(BizTycoonGameController controller)
        {
            if (Controller != null)
            {
                Controller.SnapshotUpdated -= OnSnapshotUpdated;
            }

            Controller = controller;
            Controller.SnapshotUpdated += OnSnapshotUpdated;
            OnSnapshotUpdated(Controller.LastSnapshot);
        }

        protected virtual void OnDestroy()
        {
            if (Controller != null)
            {
                Controller.SnapshotUpdated -= OnSnapshotUpdated;
            }
        }

        protected abstract void OnSnapshotUpdated(EconomySnapshot snapshot);
    }
}

