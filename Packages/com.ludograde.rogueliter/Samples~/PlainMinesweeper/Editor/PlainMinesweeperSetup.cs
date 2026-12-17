using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LudoGrade.Rogueliter.Lab.Editor
{
    /// <summary>Builds the Plain Minesweeper scene: an orthographic main camera and the game object.</summary>
    public static class PlainMinesweeperSetup
    {
        private const string SceneFolder = "Assets/RogueliterLab";
        private const string ScenePath = SceneFolder + "/PlainMinesweeper.unity";

        [MenuItem("Tools/Rogueliter Lab/Build Plain Minesweeper Scene")]
        public static void BuildScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            Directory.CreateDirectory(SceneFolder);
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject cameraObject = new("Main Camera") { tag = "MainCamera" };
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 5f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.12f, 0.13f, 0.16f);
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);

            new GameObject("Plain Minesweeper").AddComponent<PlainMinesweeper>();

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();
            Debug.Log($"[Rogueliter Lab] Built {ScenePath}. Press Play: left-click reveals, right-click or F flags, R starts a new board.");
        }
    }
}
