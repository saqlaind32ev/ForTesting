using UnityEngine;

namespace Economy
{
    [CreateAssetMenu(fileName = "CoinCounterProductionConfig", menuName = "Economy/CoinCounterProductionConfig")]
    public class CoinCounterProductionConfig : ScriptableObject
    {
        [SerializeField] public int NumOfCoins = 8;
        [Header("CounterJumpAnimation")]
        [SerializeField] public  float JumpDuration = 0.05f;
        [SerializeField] public int NumberOfJumps = 1;
        [SerializeField] public float JumpPower = 10f;

        [Header("OverlayTextAnimation")] 
        [SerializeField] public  float TextAnimStartDelay = 1f;
        [SerializeField] public  float OverlayFadeDuration = 0.2f;
        [SerializeField] public float AnimTextMoveDuration = 0.7f;
        [SerializeField] public float TextEndPosY = 400f;
        [SerializeField] public float Interval = 0.5f;

    }
}
