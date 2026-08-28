using System;

using Sirenix.OdinInspector;

namespace Rewards
{
    [Serializable]
    public class RewardData
    {
        public int Amount;
        [ValueDropdown("@IAPRewardType.IAPRewardNames")]
        public string Type;

        #region Constructors

        public RewardData(int amount, string type)
        {
            Amount = amount;
            Type = type;
        }

        #endregion

        #region Overrides

        public override bool Equals(object obj)
        {
            if (obj is null || obj is not RewardData)
            {
                return false;
            }
            
            var other = (RewardData) obj;
            return Amount == other.Amount && Type == other.Type;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Amount, Type);
        }

        #endregion

        #region Operators Overloads

        public static bool operator ==(RewardData left, RewardData right)
        {
            if (ReferenceEquals(left, right))
            {
                return true;
            }

            if (left is null || right is null)
            {
                return false;
            }
            
            return left.Equals(right);
        }
        
        public static bool operator !=(RewardData left, RewardData right)
        {
            return !(left == right);
        }

        #endregion
    }
}