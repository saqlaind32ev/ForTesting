using UnityEngine;

namespace Economy
{
    // [CreateAssetMenu(fileName = "CoinParticleTweenSO", menuName = "ScriptableObjects/CoinParticleParams")] 
    public class CoinsAnimationConfig : ScriptableObject 
    { 
        [Header("Do Path Offsets - Initial Movement")] 
        [SerializeField] public float inControlXOffsetInitial; 
        [SerializeField] public float inControlYOffsetInitial; 
        [SerializeField] public float outControlXOffsetInitial; 
        [SerializeField] public float outControlYOffsetInitial;
        
        [SerializeField] public float coinInitialDelay;
        
        [SerializeField] public float coinInitialMoveTime; 
        [SerializeField] public float coinInitialScaleTime; 
        [SerializeField] public float coinInitialColorTime; 
        [SerializeField] public float coinFinalMoveTime; 
        [SerializeField] public float coinFinalDelay;
        
        [Header("Do Path Offsets - Final Economy Coin Movement")] 
        [SerializeField] public float inControlXOffsetFinal; 
        [SerializeField] public float inControlYOffsetFinal; 
        [SerializeField] public float outControlXOffsetFinal; 
        [SerializeField] public float outControlYOffsetFinal;
        
        [SerializeField] public float randomXMax = 50f; 
        [SerializeField] public float randomXMin = -50f;
        
        [SerializeField] public float randomYMax = -85f; 
        [SerializeField] public float randomYMin = -120f;
        
        [SerializeField] public float CoinInitialScale = 1.5f; 
        [SerializeField] public float CoinFinalScale = 1.5f;
        
        [SerializeField] public float CoinMoveDuration = 1f;
        
        [Header("Do Path Offsets - Final Piggy Coin Movement")] 
        [SerializeField] public float jumpPower = 200f; 
        [SerializeField] public int numofJumps=1; 
        [SerializeField] public float jumpDuration =.5f;

        [Header("Booster Reward Animation Attributes")] 
        [SerializeField] public float BoosterInitialSize = 1f; 
        [SerializeField] public float InitialPosDuration = 0.5f; 
        [SerializeField] public float BoosterInitialDelay = 0.1f; 
        [SerializeField] public float DelayBeforeDisappear = 1.2f; 
        [SerializeField] public float FinalOutDuration = 0.8f; 
        [SerializeField] public float BoosterFinalDelay = 0.1f; 
        [SerializeField] public float WaitAfterFinishing = 0.5f;

        [Header("Booster Initial Position Attributes")] 
        [SerializeField] public float Radius = 250; 
        [SerializeField] public float AngleDelta = 60; 
    }
}
