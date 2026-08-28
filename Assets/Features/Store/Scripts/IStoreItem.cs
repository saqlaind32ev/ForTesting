namespace Monetization
{
    public interface IStoreItem 
    {
        void PurchaseItem(ItemView item, StoreIAPItem iAPItem, string itemName, int itemAmount);
    }
}
