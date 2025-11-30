namespace GameInventory
{
    public class NormalState : IItemState
    {
        public string Name
        {
            get { return "Normal"; }
        }

        public int ModifyDamage(int baseDamage)
        {
            return baseDamage;
        }

        public int ModifyDefense(int baseDefense)
        {
            return baseDefense;
        }
    }
}
