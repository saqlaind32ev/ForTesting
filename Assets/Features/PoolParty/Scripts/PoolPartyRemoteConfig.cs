using Mindstorm.RemoteConfig;

namespace PoolParty
{
    // [CreateAssetMenu(fileName = "PoolPartyRemoteConfig", menuName = "Live Ops/Pool Party/PoolPartyRemoteConfig")]
    public class PoolPartyRemoteConfig : FirebaseJsonRemoteConfig<PoolPartyRemoteData>
    {
        public PoolPartyRemoteData Config
        {
            get
            {
                if (Data == null)
                {
                    Init();
                }
                
                return Data;
            }
        }
        
        public int MinLevel
        {
            get
            {
                if (Data == null)
                {
                    return 0;
                }
                
                return Data.MinLevel;
            }
        }
    }
}