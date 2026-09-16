using Strategy.Movement;
using UnityEngine;

public class Run : Movement
{
    private void Reset() => _speed = 20f;
}
