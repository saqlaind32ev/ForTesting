using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using Mindstorm.CustomExtensions;
using Catalog;
using Sounds;

namespace MainMenu
{
    public class MainMenuCart : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Animator Animator;
        [SerializeField] private Image CartImage;
        [SerializeField] private TextMeshProUGUI LevelText;

        [Header("Objects")]
        [SerializeField] private SoundSystem SoundSystem;
        
        [Header("Config")]
        [SerializeField] private List<MainMenuCartData> CartData;
        [SerializeField] private Color GrayTextColor;
        
        #region Private Variables
        
        private MainMenuCartData _cardData;
        
        private readonly int DARK_IDLE = Animator.StringToHash("Kart-DarkIdle");
        private readonly int DARK_TO_GRAY = Animator.StringToHash("Kart-DarkToGrey");
        private readonly int GRAY_IDLE = Animator.StringToHash("Kart-GreyIdle");
        private readonly int GRAY_TO_COLOR = Animator.StringToHash("Kart-GreyToColor");
        private readonly int COLOR_IDLE = Animator.StringToHash("Kart-ColorIdle");
        private readonly int COLOR_TO_OUT = Animator.StringToHash("Kart-ColorToOut");

        #endregion
        
        #region Mono Methods
        
        private void OnDisable()
        {
            LevelText.DOKill();
        }
        
        #endregion

        #region Public Methods
        
        public void Init(int level, MainMenuCartState cartState, DifficultyLevel difficultyLevel)
        {
            var cartData = CartData.FirstOrDefault(x => x.DifficultyLevel == difficultyLevel);
            if (cartData == null) return;
            
            _cardData = cartData;
            
            CartImage.sprite = _cardData.Sprite;
            LevelText.text = level.ToString();
            
            SetState(cartState);
        }
        
        public void SetState(MainMenuCartState state)
        {
            switch (state)
            {
                case MainMenuCartState.DarkIdle:
                    Animator.Play(DARK_IDLE);
                    LevelText.color = GrayTextColor;
                    break;
                case MainMenuCartState.Gray:
                    Animator.Play(DARK_TO_GRAY);
                    LevelText.SetAlpha(0);
                    LevelText.DOFade(1, 1f);
                    LevelText.color = GrayTextColor;
                    break;
                case MainMenuCartState.GrayIdle:
                    Animator.Play(GRAY_IDLE);
                    LevelText.color = GrayTextColor;
                    LevelText.SetAlpha(0);
                    break;
                case MainMenuCartState.Color:
                    Animator.Play(GRAY_TO_COLOR);
                    SoundSystem.PlayCartRollingSound();
                    LevelText.SetAlpha(0);
                    LevelText.DOFade(1, 1f).SetDelay(0.75f);
                    LevelText.DOColor(_cardData.TextColor, 1f).SetDelay(0.75f);
                    break;
                case MainMenuCartState.ColorIdle:
                    Animator.Play(COLOR_IDLE);
                    LevelText.color = _cardData.TextColor;
                    break;
                case MainMenuCartState.Out:
                    Animator.Play(COLOR_TO_OUT);
                    LevelText.color = _cardData.TextColor;
                    break;
            }
        }
        
        #endregion
    }
    
    [Serializable]
    public class MainMenuCartData
    {
        public DifficultyLevel DifficultyLevel;
        public Sprite Sprite;
        public Color TextColor;
    }
    
    public enum MainMenuCartState
    {
        DarkIdle,
        Gray,
        GrayIdle,
        Color,
        ColorIdle,
        Out,
    }
}