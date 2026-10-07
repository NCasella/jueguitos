using Combat.Throwing;

namespace Commands
{
    public class CmdThrow : ICommand
    {
        private readonly IThrower _thrower;

        public CmdThrow(IThrower thrower) => _thrower = thrower;

        public void Execute() => _thrower.TryThrow();
    }
}
