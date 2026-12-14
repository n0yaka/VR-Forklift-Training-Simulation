using UnityEngine;
using UnityEngine.SceneManagement;
using VRConTrain.Core;

namespace VRConTrain.UI
{
    /// <summary>
    /// Loads a scene in place of the current one. Hook <see cref="Load"/> to a menu button's OnClick.
    /// </summary>
    public class SceneLoadButton : MonoBehaviour
    {
        [Tooltip("Scene name as it appears in the build's scene list.")]
        [SerializeField] private string _sceneName = "SampleScene";

        [Tooltip("Module area to open in the Modules scene (its GameObject name). Leave empty for other scenes.")]
        [SerializeField] private string _moduleArea;

        private bool _loading;

        /// <summary>Starts loading the scene. Extra clicks while it loads are ignored.</summary>
        public void Load()
        {
            if (_loading)
                return;

            SessionManager.ModuleArea = _moduleArea;
            // shortcut: single-scene load, no fade; replace with SceneLoader (additive + fade, CLAUDE.md §6.1) when Bootstrap exists.
            _loading = SceneManager.LoadSceneAsync(_sceneName) != null;
        }
    }
}
