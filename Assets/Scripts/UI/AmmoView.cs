using Actors;
using Combat.Weapons;
using Inventory;
using TMPro;
using UnityEngine;

namespace UI
{
    public class AmmoView : MonoBehaviour
    {
        [SerializeField] private Player _player;
        [SerializeField] private GameObject _root;
        [SerializeField] private TMP_Text _magazine;
        [SerializeField] private TMP_Text _reserve;

        private IEquipment _equipment;
        private IGun _gun;

        private void Start()
        {
            _equipment = _player.Equipment;
            if (_equipment != null)
            {
                _equipment.OnActiveGunChanged += Observe;
                _equipment.OnReserveChanged += Redraw;
            }

            Observe(_equipment?.ActiveGun);
        }

        private void OnDestroy()
        {
            if (_gun != null) _gun.OnMagazineChanged -= Redraw;
            if (_equipment != null)
            {
                _equipment.OnActiveGunChanged -= Observe;
                _equipment.OnReserveChanged -= Redraw;
            }
        }

        private void Observe(IGun gun)
        {
            if (_gun != null) _gun.OnMagazineChanged -= Redraw;
            _gun = gun;
            if (_gun != null) _gun.OnMagazineChanged += Redraw;

            Redraw();
        }

        private void Redraw()
        {
            bool isVisible = _gun != null;

            _root.SetActive(isVisible);
            if (!isVisible) return;

            _magazine.text = _gun.BulletCount.ToString();
            _reserve.text = _equipment.ReserveAmmo.ToString();
        }
    }
}
