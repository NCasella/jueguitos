using Strategy.Movement;
using UnityEngine;

public class Run : Movement
{

    public override float Speed => Stats.RunSpeed;
}
