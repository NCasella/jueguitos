using System.Collections.Generic;
using Actors;
using Commands;
using Core;
using Gamemodes;
using TMPro;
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
        [SerializeField] private Button _actionButton;
        [SerializeField] private TMP_Text _actionLabel;
        [SerializeField] private Button _closeButton;

        private readonly List<InventorySlotView> _views = new();

        private IInventory _bag;
        private IEquipment _hand;
        private int _selectedIndex = -1;

        public bool IsOpen { get; private set; }

        private void Awake()
        {
            if (_actionButton != null) _actionButton.onClick.AddListener(UseSelected);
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
            Unbind();
        }

        private void HandleModeChanged(GameMode mode)
        {
            if (IsOpen) Close();

            Unbind();

            var source = mode == GameMode.THIRD_PERSON ? _thirdPersonInventory : _firstPersonInventory;
            _bag = source != null ? source.Inventory : null;
            _hand = source != null ? source.GetComponent<IEquipment>() : null;

            if (_hand != null) _hand.OnChanged += HandleContentsChanged;
            else if (_bag != null) _bag.OnChanged += HandleContentsChanged;
        }

        private void Unbind()
        {
            if (_bag != null) _bag.OnChanged -= HandleContentsChanged;
            if (_hand != null) _hand.OnChanged -= HandleContentsChanged;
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

        private void HandleContentsChanged()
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
            if (slot == null || slot.IsEmpty) return;

            EventQueueManager.instance.AddCommand(new CmdUseItem(_bag, slot.Definition, _player.Life, _hand));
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
            var item = slot != null && !slot.IsEmpty ? slot.Definition : null;
            string label = item != null ? item.UseLabel : null;
            bool isInHand = item != null && _hand != null && item == _hand.Equipped;

            if (_detailName != null) _detailName.text = item != null ? item.DisplayName : string.Empty;
            if (_actionLabel != null) _actionLabel.text = label ?? string.Empty;

            if (_actionButton == null) return;

            _actionButton.gameObject.SetActive(label != null);
            _actionButton.interactable = !isInHand;
        }
    }
}
