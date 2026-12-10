using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using VRConTrain.Data;

namespace VRConTrain.Profile
{
    /// <summary>One trainee in the trainee picker.</summary>
    public sealed class TraineeCard : MonoBehaviour
    {
        [SerializeField] private Button _button;
        [SerializeField] private TMP_Text _label;

        /// <summary>Fills in the card.</summary>
        /// <param name="trainee">The trainee to show.</param>
        /// <param name="onClick">Called when the card is clicked.</param>
        public void Bind(Trainee trainee, UnityAction onClick)
        {
            _label.text = $"{trainee.DisplayName}\n{trainee.StaffId}";
            _button.onClick.AddListener(onClick);
        }
    }
}
