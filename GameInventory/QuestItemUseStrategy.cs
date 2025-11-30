namespace GameInventory
{
    public class QuestItemUseStrategy : IUseStrategy
    {
        public string Use(Item item, IInventoryContext context)
        {
            QuestItem questItem = item as QuestItem;
            if (questItem == null)
            {
                return "Этот предмет не является квестовым.";
            }

            return "Вы изучили квестовый предмет \"" + questItem.Name + "\": " + questItem.Description + ".";
        }
    }
}
