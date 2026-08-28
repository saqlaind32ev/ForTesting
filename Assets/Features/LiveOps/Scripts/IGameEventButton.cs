using System;

namespace LiveOps
{
    public interface IGameEventButton
    {
        void PlayUnlockAnimation(Action onComplete);
    }
}