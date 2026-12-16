using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace VRConTrain.Training
{
    /// <summary>
    /// A board on the player's left hand showing how many of this module's cones were hit and, if the module has
    /// pallet targets, how many are filled. It starts hidden; the scoreboard control (X on the left controller)
    /// shows and hides it.
    /// </summary>
    public sealed class TrainingScoreboard : MonoBehaviour
    {
        const string k_MapName = "Player";
        const string k_ActionName = "ToggleScoreboard";

        [SerializeField] private InputActionAsset _controls;

        [Tooltip("The module area to score. Every cone and pallet target inside it counts; those elsewhere don't.")]
        [SerializeField] private Transform _area;

        [Tooltip("The model and text. Shown and hidden by the scoreboard control.")]
        [SerializeField] private GameObject _board;

        [SerializeField] private TMP_Text _text;

        private TrainingCone[] _cones;
        private PalletTarget[] _targets;
        private TrainingPallet[] _pallets;
        private InputAction _toggle;
        private bool _wasPressed;
        private int _shownHits = -1;
        private int _shownFilled = -1;

        private void Awake()
        {
            if (_controls == null || _area == null || _board == null || _text == null)
            {
                Debug.LogError($"{nameof(TrainingScoreboard)} on {name} is missing a reference.", this);
                enabled = false;
                return;
            }

            _toggle = _controls.FindActionMap(k_MapName, true).FindAction(k_ActionName, true);
            _board.SetActive(false);
        }

        private void OnEnable() => _toggle?.Enable();

        private void OnDisable() => _toggle?.Disable();

        private void Start()
        {
            _cones = _area.GetComponentsInChildren<TrainingCone>();
            _targets = _area.GetComponentsInChildren<PalletTarget>();
            _pallets = _area.GetComponentsInChildren<TrainingPallet>();
        }

        private void Update()
        {
            // Presses are found by comparing IsPressed with last frame. WasPressedThisFrame misses XR controller
            // presses that the Input System processes outside the frame's main input update.
            var pressed = _toggle.IsPressed();
            if (pressed && !_wasPressed)
                _board.SetActive(!_board.activeSelf);

            _wasPressed = pressed;
            if (_board.activeSelf)
                ShowScore();
        }

        private void ShowScore()
        {
            var hits = 0;
            foreach (var cone in _cones)
                if (cone.WasHit)
                    hits++;

            var filled = 0;
            foreach (var target in _targets)
                if (target.IsFilledBy(_pallets))
                    filled++;

            if (hits == _shownHits && filled == _shownFilled)
                return;

            _shownHits = hits;
            _shownFilled = filled;
            var cones = $"{hits}/{_cones.Length}\ncones hit";
            _text.text = _targets.Length == 0 ? cones : $"{filled}/{_targets.Length}\npallets placed\n{cones}";
        }
    }
}
