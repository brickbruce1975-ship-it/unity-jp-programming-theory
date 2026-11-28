# Design: CAGE / Orbit vehicles

Plan for the Junior Programmer submission [Programming theory in action](https://learn.unity.com/tutorial/submission-programming-theory-in-action). Written before the scripts.

## Concept

A greybox garage of Orbit-style vehicles. A title screen names the prototype. The garage lets you pick a vehicle and call the same high-level actions on each one. Primitives or OnGUI are enough; this is not a visual showcase.

## Inheritance — objects

- `Vehicle` (abstract parent): shared identity, speed, engine lifecycle, and a movement hook.
- `Car`: a ground vehicle (the muscle-car coaster car).
- `ThrusterCraft`: a child that also applies lift (cyan thrusters).

## Polymorphism — behaviors

- Every vehicle has `Move()`. `Car` moves forward; `ThrusterCraft` moves forward and up.
- `Move(float boost)` is an overload on the parent. Child `Move()` overrides change the path, not the name of the call.
- `StatusText()` is virtual so the thruster can append lift after `base.StatusText()`.

## Encapsulation — data

- `Speed` is a property over a private backing field. The setter rejects negatives and logs an error.
- `Instance`-style or public fields that other scripts could break are avoided; name is a property with a protected setter.

## Abstraction — functions

- Callers use `StartEngine()`, `Move()`, `Shutdown()`, and `StatusText()` and do not know how lift or ground motion is done.
- `GarageDirector` talks only to the `Vehicle` type.

## Title screen

Built on its own feature branch and merged back, as the Unity Learn brief asks.
