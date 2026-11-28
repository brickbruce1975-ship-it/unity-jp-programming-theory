using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Attaches title and garage handlers at runtime. The Unity Editor was
/// not available on the authoring machine, so this was not Inspector-wired
/// or play-tested.
/// </summary>
public static class GameBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AfterSceneLoad()
    {
        var scene = SceneManager.GetActiveScene();
        var isTitle = scene.name == "Title" || scene.buildIndex == 0;
        var isGarage = scene.name == "Garage" || scene.buildIndex == 1;

        if (isTitle && Object.FindFirstObjectByType<TitleScreen>() == null)
        {
            var go = new GameObject("TitleScreen");
            go.AddComponent<TitleScreen>();
        }

        if (isGarage && Object.FindFirstObjectByType<GarageDirector>() == null)
        {
            var go = new GameObject("GarageDirector");
            go.AddComponent<GarageDirector>();
        }
    }
}
