using System.Collections.Generic;
using Mindstorm.RemoteConfig;

namespace DailyReward
{
    //[CreateAssetMenu(fileName = "DailyRewardConfig", menuName = "Live Ops/Daily Reward/DailyRewardConfig")]
    public class DailyRewardConfig : FirebaseJsonRemoteConfig<DailyRewardRemoteData>
    {
        public DailyRewardRemoteData Config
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
    }
}