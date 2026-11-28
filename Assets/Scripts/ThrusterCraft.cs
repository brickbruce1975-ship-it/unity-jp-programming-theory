using UnityEngine;

// INHERITANCE
public class ThrusterCraft : Vehicle
{
    const float DefaultSpeed = 12f;

    [SerializeField]
    float lift = 2f;

    // ENCAPSULATION
    public float Lift
    {
        get => lift;
        set
        {
            if (value < 0f)
            {
                Debug.LogError("Lift cannot be negative.");
                return;
            }

            lift = value;
        }
    }

    protected override void Awake()
    {
        base.Awake();
        DisplayName = "Orbit Thruster";
    }

    protected override void OnEngineStart()
    {
        Speed = DefaultSpeed;
    }

    // POLYMORPHISM
    public override void Move()
    {
        var motion = (Vector3.forward * Speed) + (Vector3.up * lift);
        transform.Translate(motion * Time.deltaTime);
    }

    public override string StatusText()
    {
        // Keep the parent text, then add the subclass detail.
        return base.StatusText() + $" lift={lift}";
    }
}
