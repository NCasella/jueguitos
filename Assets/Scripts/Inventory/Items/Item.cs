using Audio;
using Core;
using UnityEngine;

namespace Inventory.Items
{
    public abstract class Item : ScriptableObject, IUsableItem
    {
        [SerializeField] private string _displayName;
        [SerializeField] private Sprite _icon;
        [SerializeField] private GameMode _scope;
        [SerializeField] private bool _stackable;
        [SerializeField] private bool _autoUseOnPickup;
        [SerializeField] private bool _consumeOnUse = true;
        [SerializeField] private SoundEvent _pickUpSound;
        public string DisplayName => _displayName;
        public Sprite Icon => _icon;
        public GameMode Scope => _scope;
        public bool Stackable => _stackable;
        public bool AutoUseOnPickup => _autoUseOnPickup;
        public virtual bool ConsumeOnUse => _consumeOnUse;
        
        public SoundEvent PickUpSound => _pickUpSound;

        public abstract void Use();
    }
}
