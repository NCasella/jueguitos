using Combat.Weapons;
using Inventory;
using TMPro;
using UnityEngine;

namespace UI
{
    public class AmmoView : MonoBehaviour
    {
        [SerializeField] private GameObject _root;
        [SerializeField] private TMP_Text _magazine;
        [SerializeField] private TMP_Text _reserve;

        private IEquipment _equipment;

        private void Start()
        {
            _equipment = GetComponentInParent<IEquipment>();
            if (_equipment != null) _equipment.OnChanged += Redraw;

            Redraw();
        }

        private void OnDestroy()
        {
            if (_equipment != null) _equipment.OnChanged -= Redraw;
        }

        private void Redraw()
        {
            var gun = _equipment?.Held as IGun;

            _root.SetActive(gun != null);
            if (gun == null) return;

            _magazine.text = gun.BulletCount.ToString();
            _reserve.text = _equipment.Supply.ToString();
        }
    }
}
