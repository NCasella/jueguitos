namespace Strategy.Commands
{
    public class CmdAttack:ICommand
    {
        private IGun _owner;

        public CmdAttack(IGun owner)
        {
            this._owner = owner;
        }

        public void Execute() => _owner.Attack();

        public void UnExecute()
        {
            throw new System.NotImplementedException();
        }
    }
}