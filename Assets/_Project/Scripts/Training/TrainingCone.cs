using UnityEngine;
using VRConTrain.Forklift;

namespace VRConTrain.Training
{
    /// <summary>A cone that remembers whether the forklift or a pallet has touched it. Goes on the cone's Rigidbody object.</summary>
    public sealed class TrainingCone : MonoBehaviour
    {
        /// <summary>True once the forklift or a pallet has touched this cone. Being knocked by another cone doesn't count.</summary>
        public bool WasHit { get; private set; }

        private void OnCollisionEnter(Collision collision)
        {
            var body = collision.rigidbody;
            if (!WasHit && body != null
                && (body.TryGetComponent<ForkliftController>(out _) || body.TryGetComponent<TrainingPallet>(out _)))
                WasHit = true;
        }
    }
}
