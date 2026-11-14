using System;
using UnityEngine;

namespace Inventory
{
    public interface IHeldObject
    {
        event Action OnChanged;

        bool IsAiming { get; }
        Transform AimPoint { get; }
    }
}
