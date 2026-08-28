using DG.Tweening;
using UnityEngine;

namespace BattlePass
{
    [CreateAssetMenu(menuName = "Live Ops/Battle Pass/Battle Pass Animation Config" , fileName = "BattlePassAnimationConfig")]
    public class BattlePassAnimationConfig: ScriptableObject
    {
        [Header("Reward Collect Anim")] 
        public float IconFadeValue = 0.90f;
        public float ScaleDuration = 0.5f;
        public float FadeDelay = 0.3f;
        public float IntervalDuration = 0.3f;
        public float FadeDuration = 1f;
        public int Move_Y_Offset = 50;
        public float MoveDuration = 0.6f;
        public float WaitBeforeReseting = 0.5f;
        public Ease RewardAnimationEase = Ease.Linear;

        [Header("Scroll Animation")] 
        public float NormalizedScrollStartPosition = 0.5f;
        public float ScrollDuration = 1.5f;
        public float ScrollTime;
        public float FillBarMoveTime;
        public float CardsUpdateTime;
        public Ease ScrollEase = Ease.OutCirc;

        [Header("Lock Shake Animation")] 
        public float ShakeDuration = 0.5f;
        public Vector3 ShakeStrenght = Vector3.zero;
        public int ShakeVibrato = 20;
        public Ease ShakeEase;

        [Header("Button CTA")] 
        public Vector2 ActivateButtonSizeDownValue;
        public float ActivateButtonSizeDownDuration;
        public Vector2 ActivateButtonSizeUpValue;
        public float ActivateButtonSizeUpDuration;
        public Vector2 ActivateButtonSizeDownValue2;
        public float ActivateButtonSizeDownDuration2;
        public Vector2 ActivateButtonSizeUpValue2;
        public float ActivateButtonSizeUpDuration2;
    }
}