using System.Collections;
using System.Collections.Generic;

using UnityEngine;

using TMPro;
using DG.Tweening;
using Mindstorm.Store;

namespace BattlePass
{
    public class BattlePassInfoPopup : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Sprite CoinSprite;
        [SerializeField] private RectTransform PopupParent; 
        [SerializeField] private RectTransform TextContainer;
        [SerializeField] private RectTransform ViewportRectTransform;
        [SerializeField] private TextMeshProUGUI DescriptionText;
        [SerializeField] private List<BattlePassInfoPopupReward> Rewards;

        [Header("Objects")]
        [SerializeField] private BattlePassSystem BattlePassSystem;
        [SerializeField] private BattlePassThemesConfig BattlePassThemesConfig;

        private RectTransform _rectTransform;
        private List<IAPReward> _rewards;
        private BattlePassBubbleTypes _bubbleType;
        private bool _isStageComplete;
        private bool _isRewardPending;

        private bool _isPopupOpen;
        private Vector3 _previousPosition = Vector3.positiveInfinity;

        private bool HasPremiumPass => BattlePassSystem.HasPremiumPass;
        
        #region Public Methods
        
        public void Init(RectTransform rectTransform,BattlePassBubbleTypes bubbleType,bool isStageComplete,bool isRewardPending,List<IAPReward> rewards=null)
        {
            _rewards = rewards;
            _bubbleType = bubbleType;
            _isStageComplete = isStageComplete;
            _isRewardPending = isRewardPending;
            _rectTransform = rectTransform;
            
            SetupUI();
        }
        
        #endregion
        
        #region Private Methods

        private void SetupUI()
        {
            ClosePopup();
            SetPosition();
            SetCardState();
            SpeechBubblePopupAnim();
        }
        
        private void SetPosition()
        {
            transform.localPosition = ViewportRectTransform.InverseTransformPoint(_rectTransform.position); //- new Vector3(5f, 0f, 0f);
        }

        private void SetCardState()
        {
            var theme = BattlePassThemesConfig.GetTheme();
            
            HideRewards();
            TextContainer.gameObject.SetActive(true);
            switch (_bubbleType)
            {
                case BattlePassBubbleTypes.FreeRewardBubble:
                    
                    if (_isRewardPending) break;
                    if (_isStageComplete)
                    {
                        DescriptionText.text = "Reward Claimed!";
                        SpeechBubblePopupAnim();
                        break;
                    }
                    
                    if (_rewards!=null && _rewards.Count > 1)
                    {
                        TextContainer.gameObject.SetActive(false);
                        SetRewards();
                    }
                    else
                    {
                        DescriptionText.text = $"Collect {theme.CollectibleName} to get this reward!";
                    }
                    SpeechBubblePopupAnim();
                    break;
                case BattlePassBubbleTypes.IAPRewardBubble:
                    if (_isRewardPending && HasPremiumPass) break;
                    if (_isStageComplete)
                    {
                        DescriptionText.text = "Reward Claimed!";
                        SpeechBubblePopupAnim();
                        break;
                    }
                    
                    if (_rewards!=null && _rewards.Count > 1)
                    {
                        TextContainer.gameObject.SetActive(false);
                        SetRewards();
                        SpeechBubblePopupAnim();
                        break;
                    }
                    else
                    {
                        DescriptionText.text = $"Collect {theme.CollectibleName} to get this reward!";
                    }
                    SpeechBubblePopupAnim();
                    break;
                case BattlePassBubbleTypes.FillBarBubble:
                    if (_isStageComplete) break;
                    DescriptionText.text = $"Collect {theme.CollectibleName} to unlock stage!";
                    SpeechBubblePopupAnim();
                    break;
                case BattlePassBubbleTypes.BonusBank:
                    if (_isStageComplete && !HasPremiumPass)
                    {
                        DescriptionText.text = "Activate Gold Pass to get this reward!";
                        SpeechBubblePopupAnim();
                    }
                    else if (!_isStageComplete && !HasPremiumPass)
                    {
                        DescriptionText.text = "Unlock stage to activate Gold Pass & get reward!";
                        SpeechBubblePopupAnim();
                    }

                    break;
            }
        }

        private void SetRewards()
        {
            for (int i = 0; i < _rewards.Count; i++)
            {
                var reward = _rewards[i];
                var rewardType = _rewards[i].RewardType;
                var icon = rewardType.IsCoins ? CoinSprite : rewardType.GetIcon;
                var amountText = reward.GetRewardAmountText();
                
                Rewards[i].Init(icon, amountText);
            }
        }
        
        private void HideRewards()
        {
            foreach (var reward in Rewards)
            {
                reward.gameObject.SetActive(false);
            }
        }
        
        private void SpeechBubblePopupAnim()
        {
            PopupParent.transform.localScale = Vector3.zero;
            OpenPopup();
            PopupParent.transform.DOScale(Vector3.one, 0.2f).SetEase(Ease.OutBack);
        }

        private void OpenPopup()
        {
            if (_previousPosition == _rectTransform.position)
            {
                _previousPosition = Vector3.positiveInfinity;
                return;
            }
            Feedbacks.Instance.ButtonClick.PlayFeedbacks();
            PopupParent.gameObject.SetActive(true);
            _isPopupOpen = true;
            _previousPosition = _rectTransform.position;
            StartCoroutine(OnTouchDown());
        }

        private void ClosePopup()
        {
            PopupParent.gameObject.SetActive(false);
            _isPopupOpen = false;
        }
        
        private IEnumerator OnTouchDown()
        {
            var isButtonPressed = false;
            while (_isPopupOpen)
            {
                if (Input.touchCount > 0)
                {
                    if (isButtonPressed)
                    {
                        ClosePopup();
                        isButtonPressed = false;
                    }
                }

                if (Input.touchCount == 0)
                {
                    isButtonPressed = true;
                }

                yield return null;
            }
            
        }
        
        #endregion
        
        public enum BattlePassBubbleTypes
        {
            FreeRewardBubble,
            IAPRewardBubble,
            FillBarBubble,
            BonusBank,
        }
    }
}