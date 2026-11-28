using UnityEngine;

/// <summary>
/// Shared parent for Orbit-style vehicles in the programming-theory
/// submission. Callers should use the high-level methods and not reach
/// into subclass motion details.
/// </summary>
public abstract class Vehicle : MonoBehaviour
{
    // ENCAPSULATION
    float m_Speed;

    public float Speed
    {
        get => m_Speed;
        set
        {
            if (value < 0f)
            {
                Debug.LogError("Speed cannot be negative.");
                return;
            }

            m_Speed = value;
        }
    }

    public string DisplayName { get; protected set; } = "Vehicle";

    protected virtual void Awake() { }

    // ABSTRACTION
    public void StartEngine()
    {
        OnEngineStart();
        Debug.Log($"{DisplayName} engine started at speed {Speed}.");
    }

    public void Shutdown()
    {
        OnEngineShutdown();
        Speed = 0f;
        Debug.Log($"{DisplayName} engine stopped.");
    }

    // INHERITANCE
    protected virtual void OnEngineStart() { }

    protected virtual void OnEngineShutdown() { }

    // POLYMORPHISM (overloading)
    public abstract void Move();

    public virtual void Move(float boost)
    {
        Speed += boost;
        Move();
    }

    public virtual string StatusText()
    {
        return $"{DisplayName} speed={Speed}";
    }
}
