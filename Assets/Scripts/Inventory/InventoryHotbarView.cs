using System;
using Core;
using Gamemodes;
using UnityEngine;
using UnityEngine.UI;

namespace Inventory
{
    public class InventoryHotbarView : ModeBehaviour
    {
        [Serializable]
        private class SlotWidget
        {
            public Image icon;
            public Text count;
            public GameObject highlight;
        }

        [SerializeField] private GameObject _root;
        [SerializeField] private SlotWidget[] _slots;

        protected override void Start()
        {
            base.Start();
            ActionsManager.instance.OnInventoryChanged += HandleInventoryChanged;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            if (ActionsManager.instance != null)
                ActionsManager.instance.OnInventoryChanged -= HandleInventoryChanged;
        }

        protected override void OnModeApplied(bool isActive)
        {
            if (_root != null) _root.SetActive(isActive);
            if (isActive) Redraw(InventoryManager.instance.GetBag(ActiveMode));
        }

        private void HandleInventoryChanged(GameMode mode, PlayerInventory inventory)
        {
            if (mode != ActiveMode) return;
            Redraw(inventory);
        }

        private void Redraw(PlayerInventory inventory)
        {
            for (int i = 0; i < _slots.Length; i++)
            {
                var widget = _slots[i];
                bool hasSlot = i < inventory.Capacity;
                var slot = hasSlot ? inventory.Slots[i] : null;
                bool filled = hasSlot && !slot.IsEmpty;

                if (widget.icon != null)
                {
                    widget.icon.enabled = filled;
                    if (filled) widget.icon.sprite = slot.Definition.Icon;
                }

                if (widget.count != null)
                {
                    bool showCount = filled && slot.Definition.Stackable && slot.Count > 1;
                    widget.count.enabled = showCount;
                    if (showCount) widget.count.text = slot.Count.ToString();
                }

                if (widget.highlight != null)
                    widget.highlight.SetActive(hasSlot && i == inventory.SelectedIndex);
            }
        }
    }
}
