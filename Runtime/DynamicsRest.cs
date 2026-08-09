using System;

namespace Refactor.Dynamics
{
    /// <summary>Detects and snaps settled scalar second-order responses.</summary>
    public static class DynamicsRest
    {
        private const float TwoPi = MathF.PI * 2f;

        /// <summary>Tests whether a response is within its value-and-velocity settling region.</summary>
        /// <param name="state">Current response state.</param>
        /// <param name="target">Exact value returned after settling.</param>
        /// <param name="def">Response coefficients.</param>
        /// <param name="precision">Absolute settling tolerance.</param>
        /// <param name="result">The exact target at zero velocity when settled; otherwise <paramref name="state"/>.</param>
        /// <returns><see langword="true"/> when the response has settled.</returns>
        public static bool TryStop(
            in DynamicsState state,
            float target,
            in DynamicsDef def,
            in DynamicsPrecision precision,
            out DynamicsState result)
        {
            float error = state.Value - target;
            var isStopped = error == 0f && state.Velocity == 0f;

            if (!isStopped && def.Frequency == 0f)
            {
                isStopped = state.Velocity == 0f && MathF.Abs(error) <= precision.MaximumError;
            }
            else if (!isStopped && def.Damping >= 0f)
            {
                float omega = TwoPi * def.Frequency;
                float x = error;
                float y = state.Velocity / omega;
                x = MathF.Abs(x) / precision.MaximumError;
                y = MathF.Abs(y) / precision.MaximumError;
                isStopped = x <= 1f && y <= 1f && x * x + y * y <= 1f;
            }

            result = isStopped ? new DynamicsState(target, 0f) : state;
            return isStopped;
        }
    }
}
