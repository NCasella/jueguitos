using System.Collections.Generic;
using Actors;
using Commands;
using Core;
using Gamemodes;
using Inventory.Items;
using UnityEngine;
using UnityEngine.UI;
using Inventory;
namespace UI
{
    public class InventoryScreen : MonoBehaviour
    {
        [SerializeField] private GameObject _root;
        [SerializeField] private Player _player;
        [SerializeField] private WorldInventory _thirdPersonInventory;
        [SerializeField] private WorldInventory _firstPersonInventory;

        [Header("Slots")]
        [SerializeField] private InventorySlotView _slotPrefab;
        [SerializeField] private Transform _slotContainer;

        [Header("Detail")]
        [SerializeField] private Text _detailName;
        [SerializeField] private Button _useButton;
        [SerializeField] private Button _equipButton;
        [SerializeField] private Button _closeButton;

        private readonly List<InventorySlotView> _views = new();

        private IInventory _bag;
        private int _selectedIndex = -1;

        public bool IsOpen { get; private set; }

        private void Awake()
        {
            if (_useButton != null) _useButton.onClick.AddListener(UseSelected);
            if (_equipButton != null) _equipButton.onClick.AddListener(EquipSelected);
            if (_closeButton != null) _closeButton.onClick.AddListener(Close);
        }

        private void Start()
        {
            ActionsManager.instance.OnModeChanged += HandleModeChanged;
            HandleModeChanged(ModeManager.instance.CurrentMode);

            if (_root != null) _root.SetActive(false);
            IsOpen = false;
        }

        private void OnDestroy()
        {
            if (ActionsManager.instance != null) ActionsManager.instance.OnModeChanged -= HandleModeChanged;
            if (_bag != null) _bag.OnChanged -= HandleBagChanged;
        }

        private void HandleModeChanged(GameMode mode)
        {
            if (IsOpen) Close();

            if (_bag != null) _bag.OnChanged -= HandleBagChanged;

            var source = mode == GameMode.THIRD_PERSON ? _thirdPersonInventory : _firstPersonInventory;
            _bag = source != null ? source.Inventory : null;

            if (_bag != null) _bag.OnChanged += HandleBagChanged;
        }

        public void Toggle()
        {
            if (IsOpen) Close();
            else Open();
        }

        public void Open()
        {
            if (IsOpen || _bag == null || GameManager.instance.IsPaused) return;

            IsOpen = true;
            _selectedIndex = -1;
            if (_root != null) _root.SetActive(true);
            Redraw();
            GameManager.instance.SetPaused(true);
        }

        public void Close()
        {
            if (!IsOpen) return;

            IsOpen = false;
            if (_root != null) _root.SetActive(false);
            GameManager.instance.SetPaused(false);
        }

        private void HandleBagChanged()
        {
            if (IsOpen) Redraw();
        }

        private void HandleSlotClicked(InventorySlotView view)
        {
            _selectedIndex = view.Index;
            Redraw();
        }

        private InventorySlot SelectedSlot =>
            _bag != null && _selectedIndex >= 0 && _selectedIndex < _bag.Capacity
                ? _bag.Slots[_selectedIndex]
                : null;

        private void UseSelected()
        {
            var slot = SelectedSlot;
            if (slot == null || slot.IsEmpty || slot.Definition is not IUsableItem) return;

            EventQueueManager.instance.AddCommand(new CmdUseItem(_bag, slot.Definition, _player.Life));
        }

        private void EquipSelected()
        {
            var slot = SelectedSlot;
            if (slot == null || slot.IsEmpty || slot.Definition is not IEquippableItem || _player.Equipment == null) return;

            EventQueueManager.instance.AddCommand(new CmdEquipItem(_player.Equipment, slot.Definition));
        }

        private void EnsureSlots(int count)
        {
            while (_views.Count < count)
            {
                var view = Instantiate(_slotPrefab, _slotContainer);
                view.Clicked += HandleSlotClicked;
                _views.Add(view);
            }

            for (int i = 0; i < _views.Count; i++)
                _views[i].gameObject.SetActive(i < count);
        }

        private void Redraw()
        {
            if (_bag == null) return;

            EnsureSlots(_bag.Capacity);
            for (int i = 0; i < _bag.Capacity; i++)
                _views[i].Bind(i, _bag.Slots[i], i == _selectedIndex);

            RedrawDetail();
        }

        private void RedrawDetail()
        {
            var slot = SelectedSlot;
            bool filled = slot != null && !slot.IsEmpty;

            if (_detailName != null) _detailName.text = filled ? slot.Definition.DisplayName : string.Empty;
            if (_useButton != null) _useButton.gameObject.SetActive(filled && slot.Definition is IUsableItem);
            if (_equipButton != null) _equipButton.gameObject.SetActive(filled && slot.Definition is IEquippableItem);
        }
    }
}
