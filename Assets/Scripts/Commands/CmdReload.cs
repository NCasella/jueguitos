using Inventory;

namespace Commands
{
    public class CmdReload : ICommand
    {
        private readonly IEquipment _hand;

        public CmdReload(IEquipment hand) => _hand = hand;

        public void Execute() => _hand.Reload();
    }
}
