using System.Collections.Generic;
using GameInventory;
using Xunit;

namespace GameInventory.Tests
{
    public class InventoryTests
    {
        [Fact]
        public void AddItem_ShouldAddNewItem()
        {
            Inventory inventory = new Inventory();
            IItemFactory factory = new BasicItemFactory();

            Weapon sword = factory.CreateWeapon(1, "Sword", 10);

            bool added = inventory.AddItem(sword);
            Item fromInventory = inventory.GetItemById(1);

            Assert.True(added);
            Assert.NotNull(fromInventory);
            Assert.Equal("Sword", fromInventory.Name);
        }

        [Fact]
        public void AddItem_ShouldRejectDuplicateId()
        {
            Inventory inventory = new Inventory();
            IItemFactory factory = new BasicItemFactory();

            Weapon sword1 = factory.CreateWeapon(1, "Sword", 10);
            Weapon sword2 = factory.CreateWeapon(1, "SwordCopy", 15);

            bool addedFirst = inventory.AddItem(sword1);
            bool addedSecond = inventory.AddItem(sword2);

            List<Item> items = inventory.GetAllItems();

            Assert.True(addedFirst);
            Assert.False(addedSecond);
            Assert.Single(items);
        }

        [Fact]
        public void RemoveItem_ShouldRemoveExistingItem()
        {
            Inventory inventory = new Inventory();
            IItemFactory factory = new BasicItemFactory();

            Armor armor = factory.CreateArmor(2, "Armor", 5);
            inventory.AddItem(armor);

            bool removed = inventory.RemoveItem(2);
            Item afterRemove = inventory.GetItemById(2);

            Assert.True(removed);
            Assert.Null(afterRemove);
        }

        [Fact]
        public void UsePotion_ShouldRemovePotionFromInventory()
        {
            Inventory inventory = new Inventory();
            IItemFactory factory = new BasicItemFactory();

            Potion potion = factory.CreatePotion(3, "Healing Potion", "Восстановление здоровья");
            inventory.AddItem(potion);

            Item beforeUse = inventory.GetItemById(3);
            Assert.NotNull(beforeUse);

            string message = potion.Use(inventory);
            Item afterUse = inventory.GetItemById(3);

            Assert.Null(afterUse);
            Assert.Contains("Healing Potion", message);
        }

        [Fact]
        public void UseWeapon_ShouldReturnMessageAndStayInInventory()
        {
            Inventory inventory = new Inventory();

            WeaponBuilder builder = new WeaponBuilder();
            Weapon weapon = builder
                .WithId(4)
                .WithName("Axe")
                .WithDamage(12)
                .WithNormalState()
                .Build();

            inventory.AddItem(weapon);

            string message = weapon.Use(inventory);
            Item stillThere = inventory.GetItemById(4);

            Assert.NotNull(stillThere);
            Assert.Contains("Axe", message);
            Assert.Contains("12", message);
        }

        [Fact]
        public void UpgradeWeapon_ShouldIncreaseDamage()
        {
            IItemFactory factory = new BasicItemFactory();
            Weapon weapon = factory.CreateWeapon(5, "Dagger", 7);

            int before = weapon.Damage;

            weapon.Upgrade();
            int after = weapon.Damage;

            Assert.True(after > before);
            Assert.Equal(before + 5, after);
        }
    }
}
