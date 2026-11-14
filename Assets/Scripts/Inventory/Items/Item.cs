using Audio;
using Life;
using UnityEngine;

namespace Inventory.Items
{
    public abstract class Item : ScriptableObject
    {
        [SerializeField] private string _displayName;
        [SerializeField] private Sprite _icon;
        [SerializeField] private GameObject _previewModel;
        [SerializeField] private bool _stackable;
        [SerializeField] private SoundEvent _pickUpSound;

        public string DisplayName => _displayName;
        public Sprite Icon => _icon;
        public virtual GameObject PreviewModel => _previewModel;
        public bool Stackable => _stackable;
        public SoundEvent PickUpSound => _pickUpSound;

        public virtual string UseLabel => null;

        public virtual bool Use(IDamageable user, IEquipment hand) => false;
    }
}
