using Actors;
using Combat.Weapons;
using Core;
using Gamemodes;
using Inventory;
using TMPro;
using UnityEngine;

namespace UI
{
    public class AmmoView : ModeBehaviour
    {
        [SerializeField] private Player _player;
        [SerializeField] private GameObject _root;
        [SerializeField] private TMP_Text _magazine;
        [SerializeField] private TMP_Text _reserve;

        private IEquipment _equipment;
        private IGun _gun;

        protected override void Start()
        {
            base.Start();

            _equipment = _player.Equipment;
            _equipment.OnActiveGunChanged += Observe;
            ActionsManager.instance.OnInventoryChanged += HandleInventoryChanged;
            Observe(_equipment.ActiveGun);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            if (_gun != null) _gun.OnMagazineChanged -= Redraw;
            if (_equipment != null) _equipment.OnActiveGunChanged -= Observe;
            if (ActionsManager.instance != null)
                ActionsManager.instance.OnInventoryChanged -= HandleInventoryChanged;
        }

        protected override void OnModeApplied(bool isActive) => Redraw();

        private void Observe(IGun gun)
        {
            if (_gun != null) _gun.OnMagazineChanged -= Redraw;
            _gun = gun;
            if (_gun != null) _gun.OnMagazineChanged += Redraw;

            Redraw();
        }

        private void HandleInventoryChanged(GameMode mode, PlayerInventory inventory) => Redraw();

        private void Redraw()
        {
            bool isVisible = IsActive && _gun != null;

            _root.SetActive(isVisible);
            if (!isVisible) return;

            _magazine.text = _gun.BulletCount.ToString();
            _reserve.text = _equipment.ReserveAmmo.ToString();
        }
    }
}
