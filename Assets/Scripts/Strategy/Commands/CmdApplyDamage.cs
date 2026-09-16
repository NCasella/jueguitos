using Strategy.Life;
using UnityEngine;

namespace Strategy.Commands
{
    public class CmdApplyDamage:ICommand
    {
        private int _damageValue;
        private IDamageable _owner;

        public CmdApplyDamage(IDamageable owner, int damageValue)
        {
            this._owner = owner;
            this._damageValue = damageValue;
        }

        public void Execute()=> _owner.ApplyDamage(_damageValue);

        public void UnExecute()
        {
            throw new System.NotImplementedException();
        }
    }
}