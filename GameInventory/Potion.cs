namespace GameInventory
{
    public class Potion : Item
    {
        private string _effect;

        public string Effect
        {
            get { return _effect; }
            private set { _effect = value; }
        }

        public Potion(int id, string name, string effect, IItemState state, IUseStrategy useStrategy)
            : base(id, name, state, useStrategy)
        {
            _effect = effect;
        }

        public override string GetInfo()
        {
            return "Potion Id=" + Id + ", Name=" + Name + ", Effect=" + Effect + ", State=" + State.Name;
        }
    }
}
