using Interaction;

namespace Commands
{
    public class CmdInteract : ICommand
    {
        private readonly IInteractor _target;

        public CmdInteract(IInteractor target) => _target = target;

        public void Execute() => _target.Interact();
    }
}
