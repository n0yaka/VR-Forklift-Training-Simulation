using System.Collections.Generic;

namespace VRConTrain.Data
{
    /// <summary>Stores trainee profiles, so the storage behind it can be swapped.</summary>
    public interface IDataService
    {
        /// <summary>All trainees, oldest first.</summary>
        IReadOnlyList<Trainee> GetTrainees();

        /// <summary>Adds a trainee, or updates the one with the same <see cref="Trainee.TraineeId"/>.</summary>
        /// <exception cref="System.IO.IOException">The trainee couldn't be saved. Nothing has changed.</exception>
        void SaveTrainee(Trainee trainee);
    }
}
