namespace Refactor.Dynamics
{
    public readonly struct DynamicsState
    {
        public readonly float Value;

        public readonly float Velocity;

        public DynamicsState(float value, float velocity)
        {
            Value = value;
            Velocity = velocity;
        }
    }
}
