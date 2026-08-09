namespace Refactor.Dynamics
{
    /// <summary>Defines the coefficients of one scalar second-order response.</summary>
    public readonly struct DynamicsDef
    {
        /// <summary>Natural frequency in cycles per time unit.</summary>
        public readonly float Frequency;

        /// <summary>Damping ratio relative to critical damping.</summary>
        public readonly float Damping;

        /// <summary>Input-velocity response coefficient.</summary>
        public readonly float Response;

        /// <summary>Creates a response definition.</summary>
        /// <param name="frequency">Natural frequency in cycles per time unit.</param>
        /// <param name="damping">Damping ratio relative to critical damping.</param>
        /// <param name="response">Input-velocity response coefficient.</param>
        public DynamicsDef(float frequency, float damping, float response)
        {
            Frequency = frequency;
            Damping = damping;
            Response = response;
        }
    }
}
