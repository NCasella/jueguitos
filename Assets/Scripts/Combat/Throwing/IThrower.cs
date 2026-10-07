namespace Combat.Throwing
{
    public interface IThrower
    {
        bool IsAiming { get; }
        void SetAiming(bool isAiming);
        bool TryThrow();
    }
}
