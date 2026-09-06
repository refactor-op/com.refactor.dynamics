using System;

namespace Refactor.Dynamics
{
    /// <summary>Advances scalar second-order dynamics without retaining state.</summary>
    public static class DynamicsFilter
    {
        private const float TwoPi = MathF.PI * 2f;

        /// <summary>Advances one response state by one elapsed interval.</summary>
        /// <param name="input">Desired value and input velocity for this interval.</param>
        /// <param name="state">Response state at the start of the interval.</param>
        /// <param name="def">Response coefficients.</param>
        /// <param name="dt">Elapsed duration in the same time unit used by frequency and velocity; zero preserves <paramref name="state"/>.</param>
        /// <returns>The advanced response state.</returns>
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
