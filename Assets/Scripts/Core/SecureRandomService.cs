using System;
using System.Security.Cryptography;

/// <summary>Unbiased random numbers from a cryptographic generator.</summary>
public sealed class SecureRandomService : IRandomService
{
    private readonly RandomNumberGenerator generator = RandomNumberGenerator.Create();
    private readonly byte[] buffer = new byte[4];

    public int Next(int maxExclusive)
    {
        if (maxExclusive <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxExclusive));
        }

        // Plain "value % max" favours low numbers when max does not divide the range.
        // Values above the last full multiple of max are rejected and drawn again.
        uint max = (uint)maxExclusive;
        uint limit = uint.MaxValue - uint.MaxValue % max;
        uint value;
        do
        {
            generator.GetBytes(buffer);
            value = BitConverter.ToUInt32(buffer, 0);
        }
        while (value >= limit);

        return (int)(value % max);
    }
}
