using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace VRConTrain.Data
{
    /// <summary>Stores trainee profiles in one JSON file on the device.</summary>
    public sealed class JsonDataService : IDataService
    {
        [Serializable]
        private sealed class TraineeFile
        {
            public List<Trainee> Trainees = new List<Trainee>();
        }

        private readonly string _path;
        private List<Trainee> _trainees = new List<Trainee>();

        /// <summary>Opens the trainee file in a folder. The file is created by the first save.</summary>
        public JsonDataService(string folder)
        {
            _path = Path.Combine(folder, "trainees.json");
            if (!File.Exists(_path))
                return;

            var trainees = Parse(File.ReadAllText(_path));
            if (trainees != null)
            {
                _trainees = trainees;
                return;
            }

            // The next save replaces the file, so keep a copy of what's there.
            var copy = _path + ".damaged";
            File.Copy(_path, copy, true);
            Debug.LogError($"The trainee file can't be read. Starting with no trainees; the old file is kept as {copy}.");
        }

        /// <inheritdoc/>
        public IReadOnlyList<Trainee> GetTrainees() => _trainees;

        /// <inheritdoc/>
        public void SaveTrainee(Trainee trainee)
        {
            var trainees = new List<Trainee>(_trainees);
            var index = trainees.FindIndex(t => t.TraineeId == trainee.TraineeId);
            if (index >= 0)
                trainees[index] = trainee;
            else
                trainees.Add(trainee);

            // Written to a second file first, so losing power part-way can't damage the real one.
            var temp = _path + ".tmp";
            File.WriteAllText(temp, JsonUtility.ToJson(new TraineeFile { Trainees = trainees }, true));
            if (File.Exists(_path))
                File.Replace(temp, _path, null);
            else
                File.Move(temp, _path);

            _trainees = trainees;
        }

        private static List<Trainee> Parse(string json)
        {
            try
            {
                return JsonUtility.FromJson<TraineeFile>(json)?.Trainees;
            }
            catch (ArgumentException)
            {
                return null;
            }
        }
    }
}
