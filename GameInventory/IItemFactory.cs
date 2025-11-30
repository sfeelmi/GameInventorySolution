namespace GameInventory
{
    public interface IItemFactory
    {
        Weapon CreateWeapon(int id, string name, int damage);
        Armor CreateArmor(int id, string name, int defense);
        Potion CreatePotion(int id, string name, string effect);
        QuestItem CreateQuestItem(int id, string name, string description);
    }
}
