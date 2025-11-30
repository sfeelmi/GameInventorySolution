namespace GameInventory
{
    public class WeaponBuilder
    {
        private int _id;
        private string _name;
        private int _damage;
        private IItemState _state;
        private IUseStrategy _strategy;

        public WeaponBuilder()
        {
            _id = 0;
            _name = "Unknown Weapon";
            _damage = 1;
            _state = null;
            _strategy = null;
        }

        public WeaponBuilder WithId(int id)
        {
            _id = id;
            return this;
        }

        public WeaponBuilder WithName(string name)
        {
            _name = name;
            return this;
        }

        public WeaponBuilder WithDamage(int damage)
        {
            _damage = damage;
            return this;
        }

        public WeaponBuilder WithUpgradedState()
        {
            _state = new UpgradedState();
            return this;
        }

        public WeaponBuilder WithNormalState()
        {
            _state = new NormalState();
            return this;
        }

        public Weapon Build()
        {
            if (_state == null)
            {
                _state = new NormalState();
            }

            if (_strategy == null)
            {
                _strategy = new WeaponUseStrategy();
            }

            Weapon weapon = new Weapon(_id, _name, _damage, _state, _strategy);
            return weapon;
        }
    }
}
