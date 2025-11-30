namespace GameInventory
{
    public class Armor : Item
    {
        private int _baseDefense;

        public int BaseDefense
        {
            get { return _baseDefense; }
            private set { _baseDefense = value; }
        }

        public int Defense
        {
            get { return State.ModifyDefense(_baseDefense); }
        }

        public Armor(int id, string name, int baseDefense, IItemState state, IUseStrategy useStrategy)
            : base(id, name, state, useStrategy)
        {
            _baseDefense = baseDefense;
        }

        public void Upgrade()
        {
            SetState(new UpgradedState());
        }

        public override string GetInfo()
        {
            return "Armor Id=" + Id + ", Name=" + Name + ", Defense=" + Defense + ", State=" + State.Name;
        }
    }
}
