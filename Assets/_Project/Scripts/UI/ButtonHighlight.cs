using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace VRConTrain.UI
{
    /// <summary>Lights up a button and recolors its label while a controller points at it.</summary>
    public sealed class ButtonHighlight : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [Tooltip("Drawn over the button while it's pointed at.")]
        [SerializeField] private Graphic _highlight;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private Color _labelColor = new Color32(0xFF, 0xF0, 0xA3, 0xFF);

        private Color _normalLabelColor;

        /// <inheritdoc/>
        public void OnPointerEnter(PointerEventData eventData) => Set(true);

        /// <inheritdoc/>
        public void OnPointerExit(PointerEventData eventData) => Set(false);

        private void Awake() => _normalLabelColor = _label.color;

        // A screen that's hidden while pointed at never gets the exit event.
        private void OnDisable() => Set(false);

        private void Set(bool on)
        {
            _highlight.enabled = on;
            _label.color = on ? _labelColor : _normalLabelColor;
        }
    }
}
