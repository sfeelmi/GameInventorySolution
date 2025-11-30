using System.Collections.Generic;
using System.Text;

namespace GameInventory
{
    public class Inventory : IInventoryContext
    {
        private readonly List<Item> _items;

        public Inventory()
        {
            _items = new List<Item>();
        }

        public bool AddItem(Item item)
        {
            if (item == null)
            {
                return false;
            }

            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].Id == item.Id)
                {
                    return false;
                }
            }

            _items.Add(item);
            return true;
        }

        public bool RemoveItem(int id)
        {
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].Id == id)
                {
                    _items.RemoveAt(i);
                    return true;
                }
            }

            return false;
        }

        public Item GetItemById(int id)
        {
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].Id == id)
                {
                    return _items[i];
                }
            }

            return null;
        }

        public List<Item> GetAllItems()
        {
            return _items;
        }

        public string GetInventoryInfo()
        {
            if (_items.Count == 0)
            {
                return "Инвентарь пуст.";
            }

            StringBuilder builder = new StringBuilder();
            builder.AppendLine("Инвентарь:");

            for (int i = 0; i < _items.Count; i++)
            {
                builder.AppendLine(_items[i].GetInfo());
            }

            return builder.ToString();
        }
    }
}
