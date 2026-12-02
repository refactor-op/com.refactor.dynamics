using System;

namespace Refactor.Dynamics
{
    public static class DynamicsRest
    {
        private const float TwoPi = MathF.PI * 2f;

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
