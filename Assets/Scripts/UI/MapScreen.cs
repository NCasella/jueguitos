using Actors;
using Core;
using Map;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class MapScreen : MonoBehaviour
    {
        [SerializeField] private GameObject _root;
        [SerializeField] private FloorMap _map;
        [SerializeField] private Player _player;

        [Header("Floor")]
        [SerializeField] private Image _floorImage;
        [SerializeField] private AspectRatioFitter _floorFitter;
        [SerializeField] private TMP_Text _floorTitle;

        [SerializeField] private RectTransform _playerMarker;

        private MapFloorLabels[] _labelGroups;
        private IFloorMap _floors;
        private IMapFloor _playerFloor;
        private Vector2 _playerPoint;
        private float _playerHeading;
        private int _shownIndex;
        private bool _isControlSuspended;

        public bool IsOpen { get; private set; }

        private void Awake()
        {
            _floors = _map;
            _labelGroups = _root.GetComponentsInChildren<MapFloorLabels>(true);
        }

        private void Start()
        {
            ActionsManager.instance.OnPlayerControlSuspended += HandleControlSuspended;
            _root.SetActive(false);
        }

        private void OnDestroy()
        {
            if (ActionsManager.instance != null)
                ActionsManager.instance.OnPlayerControlSuspended -= HandleControlSuspended;
        }

        public void Toggle()
        {
            if (IsOpen) Close();
            else Open();
        }

        public void Open()
        {
            if (IsOpen || _isControlSuspended || GameManager.instance.IsPaused) return;
            if (_floors.Floors.Count == 0) return;

            GameManager.instance.SetPaused(true);
            if (!GameManager.instance.IsPaused) return;

            IsOpen = true;
            _root.SetActive(true);
            CapturePlayer();
            Show(IndexOf(_playerFloor ?? _floors.NearestFloor(_player.transform.position.y)));
        }

        public void Close()
        {
            if (!IsOpen) return;

            IsOpen = false;
            _root.SetActive(false);
            GameManager.instance.SetPaused(false);
        }

        public void ShowFloorAbove()
        {
            if (IsOpen) Show(_shownIndex + 1);
        }

        public void ShowFloorBelow()
        {
            if (IsOpen) Show(_shownIndex - 1);
        }

        private void HandleControlSuspended(bool isSuspended) => _isControlSuspended = isSuspended;

        private void CapturePlayer()
        {
            var body = _player.transform;
            _playerFloor = _floors.FloorAt(body.position.y);
            _playerPoint = _floors.ToMapPoint(body.position);
            _playerHeading = body.eulerAngles.y;
        }

        private int IndexOf(IMapFloor target)
        {
            var floors = _floors.Floors;
            for (int i = 0; i < floors.Count; i++)
                if (floors[i] == target) return i;

            return 0;
        }

        private void Show(int index)
        {
            var floors = _floors.Floors;
            _shownIndex = Mathf.Clamp(index, 0, floors.Count - 1);
            var floor = floors[_shownIndex];

            DrawFloor(floor);
            DrawLabels(floor);
            DrawPlayerMarker(floor);
        }

        private void DrawFloor(IMapFloor floor)
        {
            var image = floor.Image;
            _floorImage.sprite = image;
            _floorImage.enabled = image != null;
            if (image != null) _floorFitter.aspectRatio = image.rect.width / image.rect.height;

            _floorTitle.text = floor.DisplayName;
        }

        private void DrawLabels(IMapFloor floor)
        {
            foreach (var group in _labelGroups)
                group.gameObject.SetActive(group.Floor == floor);
        }

        private void DrawPlayerMarker(IMapFloor floor)
        {
            bool isOnShownFloor = floor == _playerFloor;
            _playerMarker.gameObject.SetActive(isOnShownFloor);
            if (!isOnShownFloor) return;

            _playerMarker.anchorMin = _playerPoint;
            _playerMarker.anchorMax = _playerPoint;
            _playerMarker.anchoredPosition = Vector2.zero;
            _playerMarker.localRotation = Quaternion.Euler(0f, 0f, -_playerHeading);
            _playerMarker.SetAsLastSibling();
        }
    }
}
