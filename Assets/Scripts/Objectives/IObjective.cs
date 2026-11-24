using System;

namespace Objectives
{
    public interface IObjective
    {
        event Action OnCompleted;

        bool IsCompleted { get; }
    }
}
