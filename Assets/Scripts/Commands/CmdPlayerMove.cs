using System;
using UnityEngine;

namespace Strategy.Commands
{
    public class CmdPlayerMove:ICommand
    {
        private IMovable _movable;
        private Func<Vector3> _direction;

        public void Execute()=> _movable.Move(_direction());

        public CmdPlayerMove(IMovable movable, Func<Vector3> direction)
        {
            _movable = movable;
            _direction = direction;
        }


    }
}
