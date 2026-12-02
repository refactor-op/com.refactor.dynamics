# com.refactor.dynamics

Unity 2023.2 C# package providing scalar float second-order spring-damper dynamics with explicit value and velocity state, a Unity-serializable validated coefficient shell, and a headless-compatible pure runtime core.

## Install

Add this Git URL in Unity Package Manager:

```text
https://github.com/refactor-op/com.refactor.dynamics.git
```

## API

```csharp
var definition = new DynamicsDef(frequency: 1f, damping: 1f, response: 1f);
var input = new DynamicsState(targetValue, targetVelocity);
state = DynamicsFilter.Step(input, state, definition, deltaTime);
DynamicsRest.TryStop(state, targetValue, definition, new DynamicsPrecision(maximumError), out state);
```

| Type | Contract |
|---|---|
| `DynamicsDef` | Frequency in cycles per time unit, damping ratio, and input-velocity response coefficient. |
| `DynamicsState` | Explicit scalar value and first derivative. |
| `DynamicsPrecision` | Absolute value tolerance used for phase-space settling. |
| `DynamicsSpec` | Unity-serializable shell that rejects non-finite values and negative frequency or damping. |

## Verification

The pure runtime core has a headless process regression suite:

```text
dotnet run --project verification~/headless/Headless.csproj
```

The Unity serialization adapter and demo scene require the Unity Editor.

## Host Requirements

Requires Unity 2023.2 or newer for package use and .NET 8 SDK for the headless core regression suite.
