using Inventory;
using Inventory.Items;
using Life;

namespace Commands
{
    public class CmdUseItem : ICommand
    {
        private readonly IInventory _bag;
        private readonly Item _item;
        private readonly IDamageable _user;
        private readonly IEquipment _hand;

        public CmdUseItem(IInventory bag, Item item, IDamageable user, IEquipment hand)
        {
            _bag = bag;
            _item = item;
            _user = user;
            _hand = hand;
        }

        public void Execute()
        {
            if (_item.Use(_user, _hand)) _bag.Consume(_item, 1);
        }
    }
}
