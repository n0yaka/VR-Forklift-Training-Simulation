using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.XR.Interaction.Toolkit.UI;

namespace VRConTrain.EditorTools
{
    /// <summary>
    /// Creates the start-up main menu scene: an XR rig, a floor and the menu prefab.
    /// </summary>
    public static class MainMenuSceneBuilder
    {
        const string k_ScenePath = "Assets/_Project/Scenes/MainMenu.unity";
        const string k_AssessmentScenePath = "Assets/Scenes/SampleScene.unity";
        const string k_RigPrefabPath = "Assets/Samples/XR Interaction Toolkit/3.4.1/Starter Assets/Prefabs/XR Origin (XR Rig).prefab";
        const string k_MenuPrefabPath = "Assets/_Project/Prefabs/UI/MainMenuUI.prefab";

        // 1.5 m in front of the player at standing eye height.
        static readonly Vector3 s_PanelPosition = new Vector3(0f, 1.5f, 1.5f);

        /// <summary>Creates (or recreates) the main menu scene and puts it first in the build's scene list.</summary>
        [MenuItem("VRConTrain/Create Main Menu Scene")]
        public static void Build()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(k_ScenePath) != null &&
                !EditorUtility.DisplayDialog("Create Main Menu Scene",
                    $"{k_ScenePath} already exists. Replace it? Any changes made to it will be lost.", "Replace", "Cancel"))
                return;

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            Object.DestroyImmediate(Object.FindAnyObjectByType<Camera>().gameObject); // the rig brings its own camera

            var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "Floor";
            floor.isStatic = true;

            var rig = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(k_RigPrefabPath), scene);

            new GameObject("EventSystem", typeof(EventSystem), typeof(XRUIInputModule));

            var menu = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(k_MenuPrefabPath), scene);
            menu.transform.position = s_PanelPosition;
            menu.GetComponent<Canvas>().worldCamera = rig.GetComponentInChildren<Camera>();

            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(k_ScenePath));
            EditorSceneManager.SaveScene(scene, k_ScenePath);

            // The app starts on the first scene in the list, and the Assessment button needs SampleScene in it.
            var others = EditorBuildSettings.scenes.Where(s => s.path != k_ScenePath && s.path != k_AssessmentScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(k_ScenePath, true), new EditorBuildSettingsScene(k_AssessmentScenePath, true) }
                .Concat(others).ToArray();

            Debug.Log($"Create Main Menu Scene: saved {k_ScenePath} and made it the first scene in the build.");
        }
    }
}
