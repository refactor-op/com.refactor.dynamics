namespace Refactor.Dynamics
{
    /// <summary>Defines the absolute phase-space tolerance used to settle a response.</summary>
    public readonly struct DynamicsPrecision
    {
        /// <summary>Maximum accepted absolute value error; settling requires a positive tolerance.</summary>
        public readonly float MaximumError;

        /// <summary>Creates a settling tolerance.</summary>
        /// <param name="maximumError">Positive maximum absolute value error.</param>
        public DynamicsPrecision(float maximumError)
        {
            MaximumError = maximumError;
        }
    }
}
