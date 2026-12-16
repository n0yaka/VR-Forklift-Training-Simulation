using UnityEngine;

namespace VRConTrain.Training
{
    /// <summary>
    /// A spot where a loaded pallet must be put down. Goes on the arrow that marks it. The object's position is the
    /// middle of the spot, on the surface the pallet will stand on.
    /// </summary>
    public sealed class PalletTarget : MonoBehaviour
    {
        const float k_HeightTolerance = 0.05f;

        [Tooltip("How far the middle of the pallet may be from the arrow, in metres.")]
        [SerializeField, Min(0.1f)] private float _radius = 0.6f;

        /// <summary>True while one of these pallets stands on this spot with all its boxes.</summary>
        public bool IsFilledBy(TrainingPallet[] pallets)
        {
            foreach (var pallet in pallets)
            {
                var offset = pallet.transform.position - transform.position;
                if (Mathf.Abs(offset.y) <= k_HeightTolerance
                    && new Vector2(offset.x, offset.z).magnitude <= _radius
                    && pallet.IsStillWithAllBoxes)
                    return true;
            }

            return false;
        }
    }
}
