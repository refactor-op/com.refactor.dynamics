namespace Refactor.Dynamics
{
    public readonly struct DynamicsPrecision
    {
        public readonly float MaximumError;

        public DynamicsPrecision(float maximumError)
        {
            MaximumError = maximumError;
        }
    }
}
