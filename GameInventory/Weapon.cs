namespace GameInventory
{
    public class Weapon : Item
    {
        private int _baseDamage;

        public int BaseDamage
        {
            get { return _baseDamage; }
            private set { _baseDamage = value; }
        }

        public int Damage
        {
            get { return State.ModifyDamage(_baseDamage); }
        }

        public Weapon(int id, string name, int baseDamage, IItemState state, IUseStrategy useStrategy)
            : base(id, name, state, useStrategy)
        {
            _baseDamage = baseDamage;
        }

        public void Upgrade()
        {
            SetState(new UpgradedState());
        }

        public override string GetInfo()
        {
            return "Weapon Id=" + Id + ", Name=" + Name + ", Damage=" + Damage + ", State=" + State.Name;
        }
    }
}
