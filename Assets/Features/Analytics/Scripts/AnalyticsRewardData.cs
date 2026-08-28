namespace Analytics
{
    public class AnalyticsRewardData
    {
        public string Name;
        public int Amount;
        public string Type;

        public AnalyticsRewardData(string name, int amount, string type)
        {
            Name = name;
            Amount = amount;
            Type = type;
        }
    }
}
