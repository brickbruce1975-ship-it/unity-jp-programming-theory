using UnityEngine;

// INHERITANCE
public class Car : Vehicle
{
    const float DefaultSpeed = 8f;

    protected override void Awake()
    {
        base.Awake();
        DisplayName = "Orbit Car";
    }

    protected override void OnEngineStart()
    {
        Speed = DefaultSpeed;
    }

    // POLYMORPHISM
    public override void Move()
    {
        transform.Translate(Vector3.forward * Speed * Time.deltaTime);
    }
}
