namespace GameInventory
{
    public abstract class Item
    {
        private readonly int _id;
        private string _name;
        private IItemState _state;
        private IUseStrategy _useStrategy;

        public int Id
        {
            get { return _id; }
        }

        public string Name
        {
            get { return _name; }
            protected set { _name = value; }
        }

        public IItemState State
        {
            get { return _state; }
        }

        protected IUseStrategy UseStrategy
        {
            get { return _useStrategy; }
        }

        protected Item(int id, string name, IItemState state, IUseStrategy useStrategy)
        {
            _id = id;
            _name = name;
            _state = state;
            _useStrategy = useStrategy;
        }

        public void SetState(IItemState state)
        {
            if (state != null)
            {
                _state = state;
            }
        }

        public string Use(IInventoryContext context)
        {
            if (_useStrategy == null)
            {
                return "Этот предмет нельзя использовать.";
            }

            return _useStrategy.Use(this, context);
        }

        public abstract string GetInfo();
    }
}
