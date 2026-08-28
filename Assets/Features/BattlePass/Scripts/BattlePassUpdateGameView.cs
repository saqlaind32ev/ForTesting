using UI;
using UnityEngine;

namespace BattlePass
{
    public class BattlePassUpdateGameView : UIView
    {
        public void CloseView()
        {
            Hide();
        }

        public void UpdateButton()
        {
#if UNITY_ANDROID
            Application.OpenURL("https://play.google.com/store/apps/details?id=com.gamebrain.hexasort&hl=en&gl=US");
#elif UNITY_IOS
            Application.OpenURL("https://apps.apple.com/us/app/hexa-sort/id6463127238");
#endif
        }
    }
}