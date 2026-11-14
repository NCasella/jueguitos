using Inventory;

namespace Commands
{
    public class CmdPrimaryAction : ICommand
    {
        private readonly IEquipment _hand;

        public CmdPrimaryAction(IEquipment hand) => _hand = hand;

        public void Execute() => _hand.PrimaryAction();
    }
}
