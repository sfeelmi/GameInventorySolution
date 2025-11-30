namespace GameInventory
{
    public interface IUseStrategy
    {
        string Use(Item item, IInventoryContext context);
    }
}
