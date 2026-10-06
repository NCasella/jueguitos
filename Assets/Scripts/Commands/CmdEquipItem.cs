using Inventory;
using Inventory.Items;

namespace Commands
{
    public class CmdEquipItem : ICommand
    {
        private readonly IEquipment _equipment;
        private readonly Item _weapon;

        public CmdEquipItem(IEquipment equipment, Item weapon)
        {
            _equipment = equipment;
            _weapon = weapon;
        }

        public void Execute() => _equipment.Equip(_weapon);
    }
}
