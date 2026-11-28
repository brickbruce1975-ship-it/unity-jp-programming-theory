using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Attaches the garage director at runtime. The Unity Editor was
/// not available on the authoring machine, so this was not Inspector-wired
/// or play-tested.
/// </summary>
public static class GameBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AfterSceneLoad()
    {
        var scene = SceneManager.GetActiveScene();
        var isGarage = scene.name == "Garage" || scene.buildIndex == 1;

        if (isGarage && Object.FindFirstObjectByType<GarageDirector>() == null)
        {
            var go = new GameObject("GarageDirector");
            go.AddComponent<GarageDirector>();
        }
    }
}
