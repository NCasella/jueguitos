using Interaction;
using Inventory;
using Movement;
using UnityEngine;

namespace Actors
{
    public class Player : Actor
    {
        public AimState Aim { get; private set; }
        public AimAssist AimAssist { get; private set; }
        public IEquipment Equipment { get; private set; }
        public IInteractor Interactor { get; } = new Interactor();

        public IMovable Walk { get; private set; }
        public IMovable Run { get; private set; }
        public IMovable Turn { get; private set; }

        protected override void Awake()
        {
            base.Awake();
            Aim = GetComponentInChildren<AimState>(true);
            AimAssist = GetComponentInChildren<AimAssist>(true);
            Equipment = GetComponentInChildren<IEquipment>(true);
            Walk = GetComponent<Walk>();
            Run = GetComponent<Run>();
            Turn = GetComponent<Turn>();
        }
    }
}
