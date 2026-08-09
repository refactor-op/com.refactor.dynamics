namespace Refactor.Dynamics
{
    /// <summary>Stores one scalar response value and its first derivative.</summary>
    public readonly struct DynamicsState
    {
        /// <summary>Current scalar value.</summary>
        public readonly float Value;

        /// <summary>Current value change per time unit.</summary>
        public readonly float Velocity;

        /// <summary>Creates a response state.</summary>
        /// <param name="value">Current scalar value.</param>
        /// <param name="velocity">Current value change per time unit.</param>
        public DynamicsState(float value, float velocity)
        {
            Value = value;
            Velocity = velocity;
        }
    }
}
