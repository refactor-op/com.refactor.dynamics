using System;
using UnityEngine;

namespace Refactor.Dynamics.Unity
{
    [Serializable]
    public struct DynamicsSpec
    {
        [SerializeField, Min(0f)] private float frequency;
        [SerializeField, Min(0f)] private float damping;
        [SerializeField] private float response;

        public DynamicsSpec(float frequency, float damping, float response)
        {
            Validate(frequency, damping, response);
            this.frequency = frequency;
            this.damping = damping;
            this.response = response;
        }

        public readonly DynamicsDef ToDef()
        {
            Validate(frequency, damping, response);
            return new DynamicsDef(frequency, damping, response);
        }

        private static void Validate(float frequency, float damping, float response)
        {
            if (float.IsNaN(frequency) || float.IsInfinity(frequency) || frequency < 0f)
                throw new ArgumentOutOfRangeException(nameof(frequency), frequency, null);
            if (float.IsNaN(damping) || float.IsInfinity(damping) || damping < 0f)
                throw new ArgumentOutOfRangeException(nameof(damping), damping, null);
            if (float.IsNaN(response) || float.IsInfinity(response))
                throw new ArgumentOutOfRangeException(nameof(response), response, null);
        }
    }
}
