namespace GameInventory
{
    public class UpgradedState : IItemState
    {
        public string Name
        {
            get { return "Upgraded"; }
        }

        public int ModifyDamage(int baseDamage)
        {
            return baseDamage + 5;
        }

        public int ModifyDefense(int baseDefense)
        {
            return baseDefense + 3;
        }
    }
}
