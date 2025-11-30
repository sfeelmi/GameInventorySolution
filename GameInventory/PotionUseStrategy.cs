namespace GameInventory
{
    public class PotionUseStrategy : IUseStrategy
    {
        public string Use(Item item, IInventoryContext context)
        {
            Potion potion = item as Potion;
            if (potion == null)
            {
                return "Этот предмет нельзя выпить как зелье.";
            }

            string message = "Вы использовали зелье \"" + potion.Name + "\". Эффект: " + potion.Effect + ".";
            context.RemoveItem(potion.Id);
            return message;
        }
    }
}
