namespace Refactor.Dynamics
{
    public readonly struct DynamicsDef
    {
        public readonly float Frequency;

        public readonly float Damping;

        public readonly float Response;

        public DynamicsDef(float frequency, float damping, float response)
        {
            Frequency = frequency;
            Damping = damping;
            Response = response;
        }
    }
}
