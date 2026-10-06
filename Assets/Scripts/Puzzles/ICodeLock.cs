namespace Puzzles
{
    public interface ICodeLock
    {
        int CodeLength { get; }
        bool TrySubmit(string attempt);
    }
}
