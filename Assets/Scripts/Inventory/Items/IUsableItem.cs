using Life;

namespace Inventory.Items
{
    public interface IUsableItem
    {
        bool Use(IDamageable life);
    }
}
