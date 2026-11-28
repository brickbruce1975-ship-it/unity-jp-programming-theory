using UnityEngine;

/// <summary>
/// Talks only to the Vehicle abstraction: start, move, boost, status,
/// shut down. It does not branch on Car vs ThrusterCraft.
/// </summary>
public class GarageDirector : MonoBehaviour
{
    Vehicle[] roster;
    int selected;
    string log = "Pick a vehicle.";
    bool running;

    public void BuildRoster()
    {
        if (roster != null)
        {
            return;
        }

        roster = new Vehicle[2];
        roster[0] = NewVehicle<Car>("Car");
        roster[1] = NewVehicle<ThrusterCraft>("ThrusterCraft");
        selected = 0;
    }

    static T NewVehicle<T>(string label) where T : Vehicle
    {
        var go = new GameObject(label);
        return go.AddComponent<T>();
    }

    public void Select(int index)
    {
        BuildRoster();
        if (index < 0 || index >= roster.Length)
        {
            return;
        }

        if (running)
        {
            Current.Shutdown();
            running = false;
        }

        selected = index;
        log = $"Selected {Current.DisplayName}.";
    }

    public void StartSelected()
    {
        BuildRoster();
        // ABSTRACTION
        Current.StartEngine();
        running = true;
        log = Current.StatusText();
    }

    public void TickMove()
    {
        if (!running)
        {
            return;
        }

        // ABSTRACTION / POLYMORPHISM: same call, different Move bodies.
        Current.Move();
        log = Current.StatusText();
    }

    public void Boost()
    {
        if (!running)
        {
            return;
        }

        Current.Move(2f);
        log = Current.StatusText();
    }

    public void StopSelected()
    {
        if (!running)
        {
            return;
        }

        Current.Shutdown();
        running = false;
        log = Current.StatusText();
    }

    Vehicle Current => roster[selected];

    void Update()
    {
        TickMove();
    }

    void OnGUI()
    {
        BuildRoster();
        const int width = 460;
        var x = (Screen.width - width) / 2;
        GUILayout.BeginArea(new Rect(x, 60, width, 520));
        GUILayout.Label("Orbit garage");
        GUILayout.Label("Same Vehicle calls; Car moves forward, ThrusterCraft also lifts.");

        GUILayout.Space(8);
        if (GUILayout.Button("Select Car"))
        {
            Select(0);
        }

        if (GUILayout.Button("Select ThrusterCraft"))
        {
            Select(1);
        }

        if (GUILayout.Button("Start engine"))
        {
            StartSelected();
        }

        if (GUILayout.Button("Boost +2"))
        {
            Boost();
        }

        if (GUILayout.Button("Shutdown"))
        {
            StopSelected();
        }

        GUILayout.Space(8);
        GUILayout.Label(log);
        GUILayout.EndArea();
    }
}
