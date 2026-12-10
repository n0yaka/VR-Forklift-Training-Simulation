using System;

namespace VRConTrain.Data
{
    /// <summary>One trainee's profile, as stored on the device.</summary>
    [Serializable]
    public sealed class Trainee
    {
        /// <summary>Unique ID made by the app. Not shown to the trainee.</summary>
        public string TraineeId;

        /// <summary>The trainee's name.</summary>
        public string DisplayName;

        /// <summary>The trainee ID used by the workplace, shown on the profile. May be empty.</summary>
        public string StaffId;

        /// <summary>Date of birth, as typed.</summary>
        public string DateOfBirth;

        /// <summary>The site the trainee works at.</summary>
        public string Site;

        /// <summary>The trainee's job role.</summary>
        public string Role;

        /// <summary>When the profile was created, in UTC (ISO 8601).</summary>
        public string CreatedAt;

        /// <summary>When the profile was last opened, in UTC (ISO 8601).</summary>
        public string LastActiveAt;
    }
}
