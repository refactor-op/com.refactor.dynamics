using System;

namespace Refactor.Dynamics
{
    public static class DynamicsFilter
    {
        private const float TwoPi = MathF.PI * 2f;

        public static DynamicsState Step(
            in DynamicsState input,
            in DynamicsState state,
            in DynamicsDef def,
            float dt)
        {
            if (dt == 0f)
                return state;

            if (def.Frequency == 0f)
                return new DynamicsState(state.Value + state.Velocity * dt, state.Velocity);

            var isAtEquilibrium = input.Value == state.Value
                                  && input.Velocity == 0f
                                  && state.Velocity == 0f;
            if (isAtEquilibrium)
                return state;

            float omega = TwoPi * def.Frequency;
            float dampingCoefficient = 2f * def.Damping / omega;
            float accelerationCoefficient = 1f / (omega * omega);
            float stableAccelerationCoefficient = MathF.Max(accelerationCoefficient, MathF.Max(dt * (dt + dampingCoefficient) * 0.5f, dt * dampingCoefficient));
            float inputVelocityScale = def.Response * def.Damping / omega;
            float value = state.Value + dt * state.Velocity;
            float velocity = state.Velocity + dt * (input.Value + inputVelocityScale * input.Velocity - value - dampingCoefficient * state.Velocity) / stableAccelerationCoefficient;
            return new DynamicsState(value, velocity);
        }
    }
}
