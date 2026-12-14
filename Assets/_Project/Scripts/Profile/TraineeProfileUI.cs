using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using VRConTrain.Core;
using VRConTrain.Data;

namespace VRConTrain.Profile
{
    /// <summary>
    /// Runs the main menu's screens: the menu itself, picking a trainee, adding a trainee, and a trainee's profile.
    /// Only one screen shows at a time.
    /// </summary>
    public sealed class TraineeProfileUI : MonoBehaviour
    {
        [Header("Screens")]
        [SerializeField] private GameObject _mainMenu;
        [SerializeField] private GameObject _selectTrainee;
        [SerializeField] private GameObject _newTrainee;
        [SerializeField] private GameObject _profilePage;
        [Tooltip("Temporary training module picker, until Noy's design is ready.")]
        [SerializeField] private GameObject _trainingPicker;

        [Header("Select Trainee")]
        [Tooltip("Hidden card that is copied for each trainee.")]
        [SerializeField] private TraineeCard _cardTemplate;

        [Header("New Trainee")]
        [SerializeField] private TMP_InputField _staffIdInput;
        [SerializeField] private TMP_InputField _nameInput;
        [SerializeField] private TMP_InputField _dateOfBirthInput;
        [SerializeField] private TMP_InputField _siteInput;
        [SerializeField] private TMP_InputField _roleInput;
        [SerializeField] private TMP_Text _formMessage;

        [Header("Profile Page")]
        [SerializeField] private TMP_Text _staffIdText;
        [SerializeField] private TMP_Text _nameText;
        [SerializeField] private TMP_Text _dateOfBirthText;
        [SerializeField] private TMP_Text _siteText;
        [SerializeField] private TMP_Text _roleText;

        private readonly List<TraineeCard> _cards = new List<TraineeCard>();
        private IDataService _data;

        /// <summary>Shows the main menu.</summary>
        public void ShowMainMenu() => Show(_mainMenu);

        /// <summary>Shows the training module picker.</summary>
        public void ShowTrainingPicker() => Show(_trainingPicker);

        /// <summary>Shows the trainee picker, with a card for every saved trainee.</summary>
        public void ShowSelectTrainee()
        {
            foreach (var card in _cards)
                Destroy(card.gameObject);

            _cards.Clear();
            foreach (var trainee in _data.GetTrainees())
            {
                var card = Instantiate(_cardTemplate, _cardTemplate.transform.parent);
                card.name = trainee.DisplayName;
                card.Bind(trainee, () => Open(trainee));
                card.gameObject.SetActive(true);
                _cards.Add(card);
            }

            Show(_selectTrainee);
        }

        /// <summary>Shows an empty form for adding a trainee.</summary>
        public void ShowNewTrainee()
        {
            foreach (var input in new[] { _staffIdInput, _nameInput, _dateOfBirthInput, _siteInput, _roleInput })
                input.text = string.Empty;

            _formMessage.text = string.Empty;
            Show(_newTrainee);
        }

        /// <summary>Saves the trainee in the form and opens their profile. Only the name is required.</summary>
        public void CreateTrainee()
        {
            var displayName = _nameInput.text.Trim();
            if (displayName.Length == 0)
            {
                _formMessage.text = "Enter a name first.";
                return;
            }

            var now = Now();
            var trainee = new Trainee
            {
                TraineeId = Guid.NewGuid().ToString(),
                DisplayName = displayName,
                StaffId = _staffIdInput.text.Trim(),
                DateOfBirth = _dateOfBirthInput.text.Trim(),
                Site = _siteInput.text.Trim(),
                Role = _roleInput.text.Trim(),
                CreatedAt = now,
                LastActiveAt = now,
            };

            if (!TrySave(trainee))
            {
                _formMessage.text = "Couldn't save. Check the headset's free space.";
                return;
            }

            ShowProfile(trainee);
        }

        private void Awake() => _data = new JsonDataService(Application.persistentDataPath);

        private void Open(Trainee trainee)
        {
            trainee.LastActiveAt = Now();
            TrySave(trainee);
            ShowProfile(trainee);
        }

        private void ShowProfile(Trainee trainee)
        {
            SessionManager.CurrentTrainee = trainee;
            _staffIdText.text = $"Trainee ID: {trainee.StaffId}";
            _nameText.text = $"Name: {trainee.DisplayName}";
            _dateOfBirthText.text = $"Date of Birth: {trainee.DateOfBirth}";
            _siteText.text = $"Site: {trainee.Site}";
            _roleText.text = $"Role: {trainee.Role}";
            Show(_profilePage);
        }

        private bool TrySave(Trainee trainee)
        {
            try
            {
                _data.SaveTrainee(trainee);
                return true;
            }
            catch (IOException exception)
            {
                Debug.LogException(exception, this);
                return false;
            }
        }

        private void Show(GameObject screen)
        {
            _mainMenu.SetActive(screen == _mainMenu);
            _selectTrainee.SetActive(screen == _selectTrainee);
            _newTrainee.SetActive(screen == _newTrainee);
            _profilePage.SetActive(screen == _profilePage);
            _trainingPicker.SetActive(screen == _trainingPicker);
        }

        private static string Now() => DateTime.UtcNow.ToString("o");
    }
}
