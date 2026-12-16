using System.Collections.Generic;
using UnityEngine;

namespace VRConTrain.Training
{
    /// <summary>A pallet that remembers which boxes it started with. Goes on the pallet's Rigidbody object.</summary>
    public sealed class TrainingPallet : MonoBehaviour
    {
        const float k_RestSpeed = 0.05f;

        // Where a box's middle must be to count as on the pallet, in the pallet's space.
        // shortcut: covers one layer of boxes, raise the height if a pallet gets a second layer.
        static readonly Bounds k_LoadSpace = new Bounds(new Vector3(0f, 0.65f, 0f), new Vector3(2f, 0.8f, 2f));

        private readonly List<Rigidbody> _boxes = new List<Rigidbody>();
        private Rigidbody _body;

        /// <summary>True while the pallet is standing still and still carries every box it started with.</summary>
        public bool IsStillWithAllBoxes
        {
            get
            {
                if (_boxes.Count == 0 || _body.linearVelocity.magnitude > k_RestSpeed)
                    return false;

                foreach (var box in _boxes)
                    if (!IsOnPallet(box))
                        return false;

                return true;
            }
        }

        private void Start()
        {
            _body = GetComponent<Rigidbody>();
            var center = transform.TransformPoint(k_LoadSpace.center);
            foreach (var hit in Physics.OverlapBox(center, k_LoadSpace.extents, transform.rotation))
            {
                var box = hit.attachedRigidbody;
                if (box != null && box != _body && IsOnPallet(box) && !_boxes.Contains(box))
                    _boxes.Add(box);
            }
        }

        private bool IsOnPallet(Rigidbody box) =>
            k_LoadSpace.Contains(transform.InverseTransformPoint(box.worldCenterOfMass));
    }
}
