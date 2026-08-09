# Refactor.Dynamics 0.1.0

Scalar second-order dynamics with explicit state.

## Install

Add this Git URL in Unity Package Manager:

```text
https://github.com/refactor-op/com.refactor.dynamics.git
```

## Use

```csharp
var definition = new DynamicsDef(frequency: 1f, damping: 1f, response: 1f);
var input = new DynamicsState(targetValue, targetVelocity);
state = DynamicsFilter.Step(input, state, definition, deltaTime);

DynamicsRest.TryStop(state, targetValue, definition, new DynamicsPrecision(maximumError), out state);
```

`Frequency` is measured in cycles per the time unit used by `deltaTime`; velocity uses that same unit.
Use a positive `MaximumError`. `DynamicsSpec` rejects non-finite values and negative frequency or damping.

## Sample

Import **Dynamics Demo** from Package Manager and open `DynamicsDemo.unity`.
