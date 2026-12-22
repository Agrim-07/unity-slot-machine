/// <summary>Source of random numbers. An interface lets tests supply fixed results.</summary>
public interface IRandomService
{
    /// <summary>Returns a number from 0 up to, but not including, maxExclusive.</summary>
    int Next(int maxExclusive);
}
