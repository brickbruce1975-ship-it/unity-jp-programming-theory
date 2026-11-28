# Programming theory in action

Junior Programmer submission for [Programming theory in action](https://learn.unity.com/tutorial/submission-programming-theory-in-action).

This is a small CAGE / Orbit vehicle prototype written as a **code submission**. It was authored on a machine that does not have the Unity Editor installed. It has **not** been opened, play-tested, or run in Unity.

Architecture is in `DESIGN.md`. The four pillars are marked in code with `// INHERITANCE`, `// POLYMORPHISM`, `// ENCAPSULATION`, and `// ABSTRACTION`.

## Pillars

| Pillar | Where |
|---|---|
| Inheritance | `Car` and `ThrusterCraft` extend `Vehicle`. `Vehicle` is abstract and holds shared engine hooks. |
| Polymorphism | `Move()` is abstract and overridden. `Move(float boost)` is an overload. `ThrusterCraft.StatusText()` overrides and then calls `base.StatusText()`. |
| Encapsulation | `Speed` and `Lift` use backing fields and setters that reject negatives. `DisplayName` has a protected setter. |
| Abstraction | `StartEngine()`, `Shutdown()`, `Move()`, and `StatusText()` hide the motion details. `GarageDirector` talks only to `Vehicle`. |

## How to open it (when you have Unity)

Target Editor version is **Unity 6000.0 LTS** (`6000.0.36f1` in `ProjectSettings/ProjectVersion.txt`), the course family named in the Junior Programmer materials. This is not the Orbit desktop configuration (Unity `6000.5.0f1`, HDRP). No Orbit assets are included.

1. Add the project folder in Unity Hub and open it with a 6000.0 LTS Editor.
2. Confirm `Assets/Scenes/Title.unity` is index 0 and `Assets/Scenes/Garage.unity` is index 1 in Build Settings.
3. Open Title and press Play, then enter the garage, start an engine, and switch vehicles.

`GameBootstrap` attaches the title and garage scripts at runtime.

## Honesty notes

- Existing Orbit scripts are almost all `MonoBehaviour` siblings, not a `Vehicle` / `Car` / `Thruster` tree, and they are not marked with the four pillar comments. The boxing arena has an `ITelemetryEmitter` interface, but that repository is private and is not this teaching project.
- The title screen was added on a feature branch and merged through a pull request, not by a direct push to `main`.
- No Unity Learn form was submitted from this repository by the authoring pass.
