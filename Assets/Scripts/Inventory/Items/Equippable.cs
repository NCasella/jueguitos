using Life;
using UnityEngine;
using UnityEngine.Serialization;

namespace Inventory.Items
{
    [CreateAssetMenu(menuName = "Items/Equippable")]
    public class Equippable : Item
    {
        private const string Label = "Equip";

        [FormerlySerializedAs("_gunPrefab")]
        [SerializeField] private HeldObject _held;
        public HeldObject Held => _held;

        [FormerlySerializedAs("_ammo")]
        [SerializeField] private Item _supply;
        public Item Supply => _supply;

        public override string UseLabel => Label;

        public override GameObject PreviewModel =>
            base.PreviewModel != null ? base.PreviewModel
            : _held != null ? _held.gameObject
            : null;

        public override bool Use(IDamageable user, IEquipment hand)
        {
            hand?.Equip(this);
            return false;
        }
    }
}
