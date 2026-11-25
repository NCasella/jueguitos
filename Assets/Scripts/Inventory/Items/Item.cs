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
        [SerializeField, TextArea] private string _pickUpMessage;

        public string DisplayName => _displayName;
        public Sprite Icon => _icon;
        public virtual GameObject PreviewModel => _previewModel;
        public bool Stackable => _stackable;
        public SoundEvent PickUpSound => _pickUpSound;
        public string PickUpMessage => _pickUpMessage;

        public virtual string UseLabel => null;

        public virtual bool Use(IDamageable user, IEquipment hand) => false;
    }
}
