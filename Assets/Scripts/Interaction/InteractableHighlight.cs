using System.Linq;
using UnityEngine;

namespace Interaction
{
    public class InteractableHighlight : MonoBehaviour
    {
        private const string EmissionKeyword = "_EMISSION";
        private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");
        private static readonly int EmissionMap = Shader.PropertyToID("_EmissionMap");
        private static readonly int BaseMap = Shader.PropertyToID("_BaseMap");

        [Tooltip("Opcional: si queda vacio, brillan todos los renderers de este objeto y sus hijos.")]
        [SerializeField] private Renderer[] _renderers;
        [SerializeField] private Color _tint = new(1f, 0.85f, 0.6f);
        [SerializeField, Min(0f)] private float _minIntensity = 0.05f;
        [SerializeField, Min(0f)] private float _maxIntensity = 0.4f;
        [SerializeField, Min(0.01f)] private float _pulseSeconds = 1.6f;

        private IConditionalInteractable _conditional;
        private Material[] _materials;
        private Color[] _originalColors;
        private Texture[] _originalMaps;
        private bool[] _originalKeywords;
        private bool _isGlowing;

        private bool ShouldGlow => _conditional == null || _conditional.IsAvailable;

        private void Awake()
        {
            _conditional = GetComponent<IConditionalInteractable>();

            var renderers = _renderers != null && _renderers.Length > 0
                ? _renderers
                : GetComponentsInChildren<Renderer>();

            _materials = renderers.SelectMany(target => target.materials)
                                  .Where(SupportsEmission)
                                  .ToArray();

            _originalColors = _materials.Select(material => material.GetColor(EmissionColor)).ToArray();
            _originalMaps = _materials.Select(material => material.GetTexture(EmissionMap)).ToArray();
            _originalKeywords = _materials.Select(material => material.IsKeywordEnabled(EmissionKeyword)).ToArray();
        }

        private void OnEnable()
        {
            if (_conditional != null) _conditional.OnAvailabilityChanged += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            if (_conditional != null) _conditional.OnAvailabilityChanged -= Refresh;
            SetGlowing(false);
        }

        private void OnDestroy()
        {
            foreach (var material in _materials) Destroy(material);
        }

        private void Update()
        {
            if (!_isGlowing) return;

            var wave = 0.5f - 0.5f * Mathf.Cos(Time.time * 2f * Mathf.PI / _pulseSeconds);
            var emission = _tint * Mathf.Lerp(_minIntensity, _maxIntensity, wave);
            foreach (var material in _materials) material.SetColor(EmissionColor, emission);
        }

        private void Refresh() => SetGlowing(ShouldGlow);

        private static bool SupportsEmission(Material material) =>
            material.HasProperty(EmissionColor) && material.HasProperty(EmissionMap);

        private static Texture BaseMapOf(Material material) =>
            material.HasProperty(BaseMap) ? material.GetTexture(BaseMap) : null;

        private void SetGlowing(bool isGlowing)
        {
            if (_isGlowing == isGlowing) return;
            _isGlowing = isGlowing;

            for (var i = 0; i < _materials.Length; i++)
            {
                var material = _materials[i];
                if (isGlowing)
                {
                    material.SetTexture(EmissionMap, BaseMapOf(material));
                    material.EnableKeyword(EmissionKeyword);
                    continue;
                }

                material.SetColor(EmissionColor, _originalColors[i]);
                material.SetTexture(EmissionMap, _originalMaps[i]);
                if (!_originalKeywords[i]) material.DisableKeyword(EmissionKeyword);
            }
        }
    }
}
