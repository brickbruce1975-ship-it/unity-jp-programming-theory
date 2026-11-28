using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Simple title screen for the programming-theory submission.
/// Added on the title-screen branch.
/// </summary>
public class TitleScreen : MonoBehaviour
{
    const int GarageSceneIndex = 1;
    string status = "";

    public void StartGarage()
    {
        if (SceneManager.sceneCountInBuildSettings > GarageSceneIndex)
        {
            SceneManager.LoadScene(GarageSceneIndex);
            return;
        }

        status = "Add Title (index 0) and Garage (index 1) to File > Build Settings.";
    }

    void OnGUI()
    {
        const int width = 420;
        var x = (Screen.width - width) / 2;
        GUILayout.BeginArea(new Rect(x, 120, width, 360));
        GUILayout.Label("CAGE / Orbit Vehicles");
        GUILayout.Label("Programming theory in action");
        GUILayout.Label("A greybox garage that shows inheritance, polymorphism, encapsulation, and abstraction.");
        GUILayout.Space(12);
        if (GUILayout.Button("Enter garage"))
        {
            StartGarage();
        }

        if (!string.IsNullOrEmpty(status))
        {
            GUILayout.Label(status);
        }

        GUILayout.EndArea();
    }
}
