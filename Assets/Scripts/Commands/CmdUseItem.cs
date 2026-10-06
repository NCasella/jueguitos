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

        public CmdUseItem(IInventory bag, Item item, IDamageable user)
        {
            _bag = bag;
            _item = item;
            _user = user;
        }

        public void Execute()
        {
            if (_item is not IUsableItem usable) return;
            if (usable.Use(_user)) _bag.Consume(_item, 1);
        }
    }
}
