using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

/// <summary>
/// Unity opens the last scene that was open, or an empty scene on a fresh clone.
/// This ensures the game's entry scene is loaded automatically on startup.
/// </summary>
[InitializeOnLoad]
internal static class OpenMainSceneOnStartup
{
    private const string MainScenePath = "Assets/Scenes/MainScene.unity";

    static OpenMainSceneOnStartup()
    {
        EditorApplication.delayCall += TryOpenMainScene;
    }

    private static void TryOpenMainScene()
    {
        Scene activeScene = SceneManager.GetActiveScene();

        // Do not override a scene the user is already working on.
        if (!string.IsNullOrEmpty(activeScene.path) || activeScene.isDirty)
        {
            return;
        }

        EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
    }
}
