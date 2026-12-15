using UnityEngine;
using VRConTrain.Forklift;

namespace VRConTrain.Training
{
    /// <summary>A cone that remembers whether the forklift has touched it. Goes on the cone's Rigidbody object.</summary>
    public sealed class TrainingCone : MonoBehaviour
    {
        /// <summary>True once the forklift has touched this cone. Being knocked by another cone doesn't count.</summary>
        public bool WasHit { get; private set; }

        private void OnCollisionEnter(Collision collision)
        {
            if (!WasHit && collision.rigidbody != null && collision.rigidbody.TryGetComponent<ForkliftController>(out _))
                WasHit = true;
        }
    }
}
