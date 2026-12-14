using UnityEngine;

namespace VRConTrain.Core
{
    /// <summary>
    /// Switches on the module area named in <see cref="SessionManager.ModuleArea"/> and switches the others off,
    /// so only one player and one forklift run at a time.
    /// </summary>
    public class ModuleAreaSwitcher : MonoBehaviour
    {
        [Tooltip("Every module area in the scene. The first one opens when no area was chosen.")]
        [SerializeField] private GameObject[] _areas;

        private void Awake() => Show(SessionManager.ModuleArea);

        /// <summary>Switches on the area with this name (the first area if none matches) and the rest off.</summary>
        public void Show(string areaName)
        {
            var target = _areas[0];
            foreach (var area in _areas)
            {
                if (area.name == areaName)
                    target = area;
            }

            // Old areas off before the new one on: the forklifts share input actions, which OnDisable turns off.
            foreach (var area in _areas)
            {
                if (area != target)
                    area.SetActive(false);
            }

            target.SetActive(true);
        }
    }
}
