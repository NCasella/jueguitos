using Inventory;

namespace Commands
{
    public class CmdReload:ICommand
    {
        private IEquipment _target;

        public CmdReload(IEquipment target)
        {
            this._target = target;
        }

        public void Execute()=>_target.ReloadWeapon();


    }
}