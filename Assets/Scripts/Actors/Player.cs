using Inventory;
using UnityEngine;

namespace Actors
{
    public class Player : Actor
    {
        public AimState Aim { get; private set; }
        public IEquipment Equipment { get; private set; }

        protected override void Awake()
        {
            base.Awake();
            Aim = GetComponentInChildren<AimState>(true);
            Equipment = GetComponentInChildren<IEquipment>(true);
        }
    }
}
