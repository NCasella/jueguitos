using Combat.Weapons;

namespace Commands
{
    public class CmdAttack:ICommand
    {
        private IGun _owner;

        public CmdAttack(IGun owner)
        {
            this._owner = owner;
        }

        public void Execute() => _owner.Attack();


    }
}