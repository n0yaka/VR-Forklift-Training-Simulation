using VRConTrain.Data;

namespace VRConTrain.Core
{
    /// <summary>Holds the trainee who is using the simulator, across scenes.</summary>
    public static class SessionManager
    {
        // shortcut: static holder, move to the Bootstrap scene when module sessions exist (CLAUDE.md §6.1).

        /// <summary>The active trainee, or null if none has been picked yet.</summary>
        public static Trainee CurrentTrainee { get; set; }
    }
}
