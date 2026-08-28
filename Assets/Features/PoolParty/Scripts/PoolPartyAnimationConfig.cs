using UnityEngine;
using DG.Tweening;
using Sirenix.OdinInspector;

namespace PoolParty
{
    //[CreateAssetMenu(fileName = "PoolPartyAnimationConfig", menuName = "Live Ops/Pool Party/PoolPartyAnimationConfig")]
    public class PoolPartyAnimationConfig : ScriptableObject
    {
        [TabGroup("Match Making View Config")] public float ObjectsScaleInitialDelay;
        [TabGroup("Match Making View Config")] public float ObjectsScaleDuration;
        [TabGroup("Match Making View Config")] public Ease ObjectsScaleEase;
        [TabGroup("Match Making View Config")] public float UsersTextCounterDuration; 
        [TabGroup("Match Making View Config")] public Ease UsersTextCounterEase;
        [TabGroup("Match Making View Config")] public float UserCardScaleDuration;
        [TabGroup("Match Making View Config")] public Ease UserCardScaleEase;
        [TabGroup("Match Making View Config")] public Vector3 UserCardMinScale;
        [TabGroup("Match Making View Config")] public Vector3 UserCardMaxScale;
        [TabGroup("Match Making View Config")] public float ContinueButtonShowDelay;
        
        [TabGroup("Pool Party View Config")] public float CounterScaleSize;
        [TabGroup("Pool Party View Config")] public float CounterScaleDuration;
        [TabGroup("Pool Party View Config")] public float CounterDelayBetweenScale;
        [TabGroup("Pool Party View Config")] public Ease CounterScaleEase;
        [TabGroup("Pool Party View Config")] public float CounterTextUpdateDuration;
        [TabGroup("Pool Party View Config")] public Ease CounterTextUpdateEase;
        [TabGroup("Pool Party View Config")] public float CollectionParticlesDelay;
        [TabGroup("Pool Party View Config")] public float UserCardJumpSoundDelay;
        [TabGroup("Pool Party View Config")] public float UserCardMoveInitialDelay;
        [TabGroup("Pool Party View Config")] public float UserCardMoveDuration;
        [TabGroup("Pool Party View Config")] public Ease UserCardMoveEase;
        [TabGroup("Pool Party View Config")] public float UserCardFallSoundDelay;
        [TabGroup("Pool Party View Config")] public float UserCardFallInitialDelay;
        [TabGroup("Pool Party View Config")] public float UserCardFallDuration;
        [TabGroup("Pool Party View Config")] public Ease UserCardFallEase;
        [TabGroup("Pool Party View Config")] public float UserCardMoveInBetweenDelay;
        [TabGroup("Pool Party View Config")] public float FloaterScaleUpDuration;
        [TabGroup("Pool Party View Config")] public Ease FloaterShowEase;
        [TabGroup("Pool Party View Config")] public float SkipTextScaleDuration;
        [TabGroup("Pool Party View Config")] public Ease SkipTextScaleEase;
    }
}