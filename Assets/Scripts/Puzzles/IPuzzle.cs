using System;

namespace Puzzles
{
    public interface IPuzzle
    {
        event Action OnSolved;

        bool IsSolved { get; }
    }
}
