using UnityEngine;

namespace UI
{
    public class IAPOfferView : UIView
    {
        #region Properties

        private bool HasInternetConnectivity
        {
            get
            {
                return Application.internetReachability != NetworkReachability.NotReachable;
            }
        }

        public bool CanInitiatePurchase
        {
            get
            {
                if (!HasInternetConnectivity)
                {
                    //NoInternetView.Create(null);
                    return false;
                }

                return true;
            }
        }

        #endregion
    }
}
