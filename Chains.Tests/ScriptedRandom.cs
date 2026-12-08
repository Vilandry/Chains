namespace Chains.Tests;

/// <summary>
/// Dice for tests: returns the queued rolls in order, then always the lowest possible value
/// (which for encounters means "nothing happens"). A queued roll outside the asked range fails the test.
/// </summary>
public class ScriptedRandom : Random
{
    private readonly Queue<int> _rolls = new();

    public void Queue(params int[] rolls)
    {
        foreach (var roll in rolls)
        {
            _rolls.Enqueue(roll);
        }
    }

    public override int Next(int minValue, int maxValue)
    {
        if (!_rolls.TryDequeue(out var roll))
        {
            return minValue;
        }

        if (roll < minValue || roll >= maxValue)
        {
            throw new InvalidOperationException($"Scripted roll {roll} is outside [{minValue}, {maxValue}).");
        }

        return roll;
    }

    public override int Next(int maxValue) => Next(0, maxValue);
}
