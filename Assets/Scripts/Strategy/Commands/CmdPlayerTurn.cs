using UnityEngine;   
namespace Strategy.Commands
{
    public class CmdPlayerTurn:ICommand
    {
        private IMovable _movable;
        private Vector3 _direction;
        public void Execute()=> _movable.Move(_direction);
        public CmdPlayerTurn(IMovable movable, Vector3 direction)
        {
            _movable = movable;
            _direction = direction;
        }
        public void UnExecute()
        {
        }
    }
    
}