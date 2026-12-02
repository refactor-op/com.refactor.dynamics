using System;
using Refactor.Dynamics;

public static class Program
{
    private static int _checks;

    public static int Main()
    {
        try
        {
            TestZeroFrequencyIntegration();
            TestZeroElapsedTime();
            TestCriticalDampingConverges();
            TestTryStop();
            Console.WriteLine($"dynamics headless e2e passed: {_checks} checks");
            return 0;
        }
        catch (Exception failure)
        {
            Console.Error.WriteLine(failure.Message);
            return 1;
        }
    }

    private static void TestZeroFrequencyIntegration()
    {
        var input = new DynamicsState(100f, 20f);
        var state = new DynamicsState(2f, 3f);
        var definition = new DynamicsDef(0f, 1f, 1f);
        var result = DynamicsFilter.Step(input, state, definition, 0.5f);
        Equal(3.5f, result.Value, "zero frequency integrates value");
        Equal(3f, result.Velocity, "zero frequency preserves velocity");
    }

    private static void TestZeroElapsedTime()
    {
        var input = new DynamicsState(10f, 2f);
        var state = new DynamicsState(2f, 3f);
        var definition = new DynamicsDef(1f, 1f, 1f);
        var result = DynamicsFilter.Step(input, state, definition, 0f);
        Equal(state.Value, result.Value, "zero elapsed value");
        Equal(state.Velocity, result.Velocity, "zero elapsed velocity");
    }

    private static void TestCriticalDampingConverges()
    {
        var input = new DynamicsState(1f, 0f);
        var state = new DynamicsState(0f, 0f);
        var definition = new DynamicsDef(1f, 1f, 0f);
        for (var index = 0; index < 200; index++)
            state = DynamicsFilter.Step(input, state, definition, 0.05f);
        Near(1f, state.Value, 0.01f, "critical damping converges to target");
        Near(0f, state.Velocity, 0.05f, "critical damping velocity settles");
    }

    private static void TestTryStop()
    {
        var definition = new DynamicsDef(1f, 1f, 0f);
        var precision = new DynamicsPrecision(0.01f);
        var stopped = DynamicsRest.TryStop(new DynamicsState(1.001f, 0.001f), 1f, definition, precision, out var result);
        Equal(true, stopped, "settled state stops");
        Equal(1f, result.Value, "stop snaps value");
        Equal(0f, result.Velocity, "stop snaps velocity");

        stopped = DynamicsRest.TryStop(new DynamicsState(1.2f, 0.1f), 1f, definition, precision, out result);
        Equal(false, stopped, "unsettled state continues");
        Equal(1.2f, result.Value, "unsettled value unchanged");
        Equal(0.1f, result.Velocity, "unsettled velocity unchanged");

        var zeroFrequency = new DynamicsDef(0f, 1f, 1f);
        stopped = DynamicsRest.TryStop(new DynamicsState(1.005f, 0f), 1f, zeroFrequency, precision, out result);
        Equal(true, stopped, "zero frequency tolerance stops");
    }

    private static void Equal<T>(T expected, T actual, string name) where T : IEquatable<T>
    {
        _checks++;
        if (!expected.Equals(actual))
            throw new InvalidOperationException($"{name}: expected {expected}, got {actual}");
    }

    private static void Near(float expected, float actual, float tolerance, string name)
    {
        _checks++;
        if (MathF.Abs(expected - actual) > tolerance)
            throw new InvalidOperationException($"{name}: expected {expected} +/- {tolerance}, got {actual}");
    }
}
