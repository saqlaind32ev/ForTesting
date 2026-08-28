using UnityEngine;

using System;
using Mindstorm.Events;

namespace ApplicationFlow
{
    [CreateAssetMenu(fileName = "e_", menuName = "Events/IAP Purchased Event")]
    public class IAPPurchasedEvent : GameEventWithParam<IAPPurchaseData>
    {
        public override void Raise(IAPPurchaseData t)
        {
            base.Raise(t);
        }
    }

    [Serializable]
    public class IAPPurchaseData
    {
        public string SKU;
        public float Price;
    }
}