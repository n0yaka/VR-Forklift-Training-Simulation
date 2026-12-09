using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.UI;
using VRConTrain.UI;

namespace VRConTrain.EditorTools
{
    /// <summary>
    /// Creates the start-up main menu scene: an XR rig, a floor and a world-space panel with the module buttons.
    /// Only Assessment does something for now (loads SampleScene); the other buttons have no OnClick yet.
    /// </summary>
    public static class MainMenuSceneBuilder
    {
        const string k_ScenePath = "Assets/_Project/Scenes/MainMenu.unity";
        const string k_AssessmentScenePath = "Assets/Scenes/SampleScene.unity";
        const string k_RigPrefabPath = "Assets/Samples/XR Interaction Toolkit/3.4.1/Starter Assets/Prefabs/XR Origin (XR Rig).prefab";

        // 1 canvas pixel = 1 mm, so the panel is 0.8 x 0.9 m, 1.5 m in front of the player at standing eye height.
        const float k_PixelSize = 0.001f;
        static readonly Vector2 s_PanelSize = new Vector2(800f, 900f);
        static readonly Vector3 s_PanelPosition = new Vector3(0f, 1.5f, 1.5f);
        static readonly Vector2 s_ButtonSize = new Vector2(600f, 110f);

        static readonly string[] s_ButtonLabels = { "Profile", "Training Modules", "Pre-Inspection Module", "Assessment" };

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

            BuildPanel(rig.GetComponentInChildren<Camera>());

            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(k_ScenePath));
            EditorSceneManager.SaveScene(scene, k_ScenePath);

            // The app starts on the first scene in the list, and the Assessment button needs SampleScene in it.
            var others = EditorBuildSettings.scenes.Where(s => s.path != k_ScenePath && s.path != k_AssessmentScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(k_ScenePath, true), new EditorBuildSettingsScene(k_AssessmentScenePath, true) }
                .Concat(others).ToArray();

            Debug.Log($"Create Main Menu Scene: saved {k_ScenePath} and made it the first scene in the build.");
        }

        static void BuildPanel(Camera eventCamera)
        {
            var canvasObject = new GameObject("Main Menu Canvas", typeof(Canvas), typeof(TrackedDeviceGraphicRaycaster));
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = eventCamera;

            var canvasRect = (RectTransform)canvasObject.transform;
            canvasRect.sizeDelta = s_PanelSize;
            canvasRect.localScale = Vector3.one * k_PixelSize;
            canvasRect.position = s_PanelPosition;

            var background = canvasObject.AddComponent<Image>();
            background.color = new Color(0.10f, 0.13f, 0.18f, 0.95f);

            var title = new GameObject("Title", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
            title.transform.SetParent(canvasRect, false);
            title.rectTransform.sizeDelta = new Vector2(s_PanelSize.x, 140f);
            title.rectTransform.anchoredPosition = new Vector2(0f, 330f);
            title.text = "VR-ConTrain";
            title.fontSize = 72f;
            title.alignment = TextAlignmentOptions.Center;

            for (var i = 0; i < s_ButtonLabels.Length; i++)
            {
                var buttonObject = TMP_DefaultControls.CreateButton(new TMP_DefaultControls.Resources());
                buttonObject.name = $"{s_ButtonLabels[i]} Button";
                var rect = (RectTransform)buttonObject.transform;
                rect.SetParent(canvasRect, false);
                rect.sizeDelta = s_ButtonSize;
                rect.anchoredPosition = new Vector2(0f, 150f - i * 140f);

                var label = buttonObject.GetComponentInChildren<TextMeshProUGUI>();
                label.text = s_ButtonLabels[i];
                label.fontSize = 44f;
            }

            // Only Assessment works for now; Profile, Training and Pre-Inspection get their OnClick later.
            var assessment = canvasRect.Find("Assessment Button");
            var loader = assessment.gameObject.AddComponent<SceneLoadButton>();
            UnityEventTools.AddPersistentListener(assessment.GetComponent<Button>().onClick, loader.Load);
        }
    }
}
