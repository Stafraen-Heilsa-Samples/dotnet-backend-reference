using System.Security.Cryptography;
using Directorate.Health.Audit.Core.Providers.Interfaces.Providers;

namespace Directorate.Health.Audit.Core.Providers.Providers;

/// <inheritdoc />
public class PasswordProvider : IPasswordProvider
{
    private readonly char[] symbols = "!@#$%^&*()_-+[{]}:>|/?".ToCharArray();

    /// <inheritdoc />
    public string NewPassword(int length = 64, int maximumNumberOfSymbolsInPassword = 0)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(length, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(length, 128);
        ArgumentOutOfRangeException.ThrowIfLessThan(maximumNumberOfSymbolsInPassword, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(maximumNumberOfSymbolsInPassword, length);

        using var rng = RandomNumberGenerator.Create();
        var characterBuffer = new char[length];
        var byteBuffer = new byte[length];
        rng.GetBytes(byteBuffer);

        for (var i = 0; i < length; i++)
        {
            var idx = byteBuffer[i] % 62;
            switch (idx)
            {
                case < 10:
                    characterBuffer[i] = (char)('0' + idx);
                    break;
                case < 36:
                    characterBuffer[i] = (char)('A' + idx - 10);
                    break;
                default:
                    characterBuffer[i] = (char)('a' + idx - 36);
                    break;
            }
        }

        // Replace characters in the buffer with symbols, note that this might generate
        // fewer passwords than is specified in maximumNumberOfSymbolsInPassword if
        // the same k index value is chosen more than once
        for (var i = 0; i < maximumNumberOfSymbolsInPassword; i++)
        {
            int k;
            do
            {
                k = GetRandomInt(rng, length);
            }
            while (!char.IsLetterOrDigit(characterBuffer[k]));
            characterBuffer[k] = symbols[GetRandomInt(rng, symbols.Length)];
        }

        return new string(characterBuffer);
    }

    private static int GetRandomInt(RandomNumberGenerator randomGenerator, int maxInput)
    {
        var buffer = new byte[4];
        randomGenerator.GetBytes(buffer);
        return Math.Abs(BitConverter.ToInt32(buffer) % maxInput);
    }
}
