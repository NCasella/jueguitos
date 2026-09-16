namespace Strategy.Commands
{
    public class CmdReload:ICommand
    {
        private IGun  _owner;

        public CmdReload(IGun owner)
        {
            this._owner = owner;
        }

        public void Execute()=>_owner.Reload();

        public void UnExecute()
        {
            throw new System.NotImplementedException();
        }
    }
}