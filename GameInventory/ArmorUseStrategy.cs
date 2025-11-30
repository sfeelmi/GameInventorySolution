namespace GameInventory
{
    public class ArmorUseStrategy : IUseStrategy
    {
        public string Use(Item item, IInventoryContext context)
        {
            Armor armor = item as Armor;
            if (armor == null)
            {
                return "Этот предмет нельзя надеть как броню.";
            }

            int defense = armor.Defense;
            return "Вы экипировали броню \"" + armor.Name + "\". Защита: " + defense + ".";
        }
    }
}
