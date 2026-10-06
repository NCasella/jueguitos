namespace Doors
{
    public interface IOpenable
    {
        bool IsOpen { get; }
        void Open();
    }
}
