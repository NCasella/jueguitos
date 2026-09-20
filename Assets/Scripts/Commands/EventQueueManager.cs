using System.Collections.Generic;
using UnityEngine;

namespace Strategy.Commands
{
    public class EventQueueManager:MonoBehaviour
    {
        public static EventQueueManager instance;
        private void Awake()
        {
            if (instance != null && instance != this) { Destroy(gameObject); return; }
            instance = this;
        }

        private Queue<ICommand> _commands = new Queue<ICommand>();
        
        public void AddCommand(ICommand command) => _commands.Enqueue(command);
        public void RemoveCommand(ICommand command) => _commands.Dequeue();

        private void Update()
        {
            while (_commands.Count > 0)
            {
                _commands.Dequeue().Execute();
            }
        }
    }
}