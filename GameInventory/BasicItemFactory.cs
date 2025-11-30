namespace GameInventory
{
    public class BasicItemFactory : IItemFactory
    {
        public Weapon CreateWeapon(int id, string name, int damage)
        {
            IItemState state = new NormalState();
            IUseStrategy strategy = new WeaponUseStrategy();
            return new Weapon(id, name, damage, state, strategy);
        }

        public Armor CreateArmor(int id, string name, int defense)
        {
            IItemState state = new NormalState();
            IUseStrategy strategy = new ArmorUseStrategy();
            return new Armor(id, name, defense, state, strategy);
        }

        public Potion CreatePotion(int id, string name, string effect)
        {
            IItemState state = new NormalState();
            IUseStrategy strategy = new PotionUseStrategy();
            return new Potion(id, name, effect, state, strategy);
        }

        public QuestItem CreateQuestItem(int id, string name, string description)
        {
            IItemState state = new NormalState();
            IUseStrategy strategy = new QuestItemUseStrategy();
            return new QuestItem(id, name, description, state, strategy);
        }
    }
}
