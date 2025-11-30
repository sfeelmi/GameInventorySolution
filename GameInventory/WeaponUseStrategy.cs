namespace GameInventory
{
    public class WeaponUseStrategy : IUseStrategy
    {
        public string Use(Item item, IInventoryContext context)
        {
            Weapon weapon = item as Weapon;
            if (weapon == null)
            {
                return "Этот предмет нельзя использовать как оружие.";
            }

            int damage = weapon.Damage;
            return "Вы атаковали врага оружием \"" + weapon.Name + "\" и нанесли " + damage + " урона.";
        }
    }
}
