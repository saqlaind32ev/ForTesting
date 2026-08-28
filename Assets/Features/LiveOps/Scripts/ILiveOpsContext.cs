using Monetization;

namespace LiveOps
{
    public interface ILiveOpsContext
    {
        bool IsUnlocked(Feature eventType);
        void MarkUnlocked(Feature feature);
    }
}