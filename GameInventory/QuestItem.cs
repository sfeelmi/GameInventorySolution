namespace GameInventory
{
    public class QuestItem : Item
    {
        private string _description;

        public string Description
        {
            get { return _description; }
            private set { _description = value; }
        }

        public QuestItem(int id, string name, string description, IItemState state, IUseStrategy useStrategy)
            : base(id, name, state, useStrategy)
        {
            _description = description;
        }

        public override string GetInfo()
        {
            return "QuestItem Id=" + Id + ", Name=" + Name + ", Description=" + Description + ", State=" + State.Name;
        }
    }
}
