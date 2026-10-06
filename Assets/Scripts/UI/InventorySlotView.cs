using System;
using UnityEngine;
using UnityEngine.UI;
using Inventory;
namespace UI
{
    public class InventorySlotView : MonoBehaviour
    {
        [SerializeField] private Button _button;
        [SerializeField] private Image _icon;
        [SerializeField] private Text _count;
        [SerializeField] private GameObject _highlight;

        public event Action<InventorySlotView> Clicked;

        public int Index { get; private set; }

        private void Awake()
        {
            if (_button != null) _button.onClick.AddListener(() => Clicked?.Invoke(this));
        }

        public void Bind(int index, InventorySlot slot, bool selected)
        {
            Index = index;
            bool filled = slot != null && !slot.IsEmpty;

            if (_icon != null)
            {
                _icon.enabled = filled;
                if (filled) _icon.sprite = slot.Definition.Icon;
            }

            if (_count != null)
            {
                bool showCount = filled && slot.Definition.Stackable && slot.Count > 1;
                _count.enabled = showCount;
                if (showCount) _count.text = slot.Count.ToString();
            }

            if (_highlight != null) _highlight.SetActive(selected);
            if (_button != null) _button.interactable = filled;
        }
    }
}
