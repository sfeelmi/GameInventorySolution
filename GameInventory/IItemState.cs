namespace GameInventory
{
    public interface IItemState
    {
        string Name { get; }
        int ModifyDamage(int baseDamage);
        int ModifyDefense(int baseDefense);
    }
}
