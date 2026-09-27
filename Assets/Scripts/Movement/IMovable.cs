using System.Collections;
using UnityEngine;
using System.Collections.Generic;

namespace Movement
{
    public interface IMovable
    {
        float Speed {get;}

        void Move(Vector3 direction);
    }
}
