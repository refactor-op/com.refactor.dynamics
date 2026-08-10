using System;
using UnityEngine;

namespace Refactor.Dynamics.Unity
{
    /// <summary>Provides Unity-serializable, validated second-order response coefficients.</summary>
    [Serializable]
    public struct DynamicsSpec
    {
        [SerializeField, Min(0f)] private float frequency;
        [SerializeField, Min(0f)] private float damping;
        [SerializeField] private float response;

        /// <summary>Creates validated response coefficients.</summary>
        /// <param name="frequency">Finite, non-negative natural frequency in cycles per time unit.</param>
        /// <param name="damping">Finite, non-negative damping ratio.</param>
        /// <param name="response">Finite input-velocity response coefficient.</param>
        /// <exception cref="ArgumentOutOfRangeException">A value is non-finite, or frequency or damping is negative.</exception>
        public DynamicsSpec(float frequency, float damping, float response)
        {
            Validate(frequency, damping, response);
            this.frequency = frequency;
            this.damping = damping;
            this.response = response;
        }

        /// <summary>Returns the validated runtime definition.</summary>
        /// <exception cref="ArgumentOutOfRangeException">Serialized values violate the coefficient domain.</exception>
        public readonly DynamicsDef ToDef()
        {
            Validate(frequency, damping, response);
            return new DynamicsDef(frequency, damping, response);
        }

        private static void Validate(float frequency, float damping, float response)
        {
            if (float.IsNaN(frequency) || float.IsInfinity(frequency) || frequency < 0f)
                throw new ArgumentOutOfRangeException(nameof(frequency), frequency, "Frequency must be finite and non-negative.");
            if (float.IsNaN(damping) || float.IsInfinity(damping) || damping < 0f)
                throw new ArgumentOutOfRangeException(nameof(damping), damping, "Damping must be finite and non-negative.");
            if (float.IsNaN(response) || float.IsInfinity(response))
                throw new ArgumentOutOfRangeException(nameof(response), response, "Response must be finite.");
        }
    }
}
