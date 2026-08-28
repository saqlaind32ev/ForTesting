using System.Collections.Generic;
using UnityEngine;
using Mindstorm.Store;

namespace BattlePass
{
    public interface IBattlePassView
    {
        void OpenInfoSpeechBubble(RectTransform rectTransform, BattlePassInfoPopup.BattlePassBubbleTypes bubbleType, 
            bool isStageComplete, bool isRewardPending = false, List<IAPReward> rewards = null);
        bool FreeRewardClaimed(RectTransform rectTransform, int index);
        bool PaidRewardClaimed(RectTransform rectTransform, int index);
        void OpenBonusBankSpeechBubble();
        GameObject GetInfoView();
    }
}