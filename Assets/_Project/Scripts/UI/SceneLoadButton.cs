using UnityEngine;
using UnityEngine.SceneManagement;

namespace VRConTrain.UI
{
    /// <summary>
    /// Loads a scene in place of the current one. Hook <see cref="Load"/> to a menu button's OnClick.
    /// </summary>
    public class SceneLoadButton : MonoBehaviour
    {
        [Tooltip("Scene name as it appears in the build's scene list.")]
        [SerializeField] private string _sceneName = "SampleScene";

        private bool _loading;

        /// <summary>Starts loading the scene. Extra clicks while it loads are ignored.</summary>
        public void Load()
        {
            if (_loading)
                return;

            // shortcut: single-scene load, no fade; replace with SceneLoader (additive + fade, CLAUDE.md §6.1) when Bootstrap exists.
            _loading = SceneManager.LoadSceneAsync(_sceneName) != null;
        }
    }
}
