namespace Directorate.Health.Audit.Core.Providers.Interfaces.Providers;

/// <summary>
/// Provides a set of methods and properties that you can use to accurately measure elapsed time
/// </summary>
public interface IStopwatchProvider
{
    /// <summary>
    /// Gets the total elapsed time measured by the current instance
    /// </summary>
    /// <returns>A read-only <see cref="T:System.TimeSpan" /> representing the total elapsed time measured by the current instance.</returns>
    public TimeSpan Elapsed { get; }

    /// <summary>
    /// Starts a new Stopwatch
    /// </summary>
    /// <returns>a new IStopwatchProvider that is already running</returns>
    public IStopwatchProvider StartNew();

    /// <summary>
    /// Starts measuring elapsed time for an interval
    /// </summary>
    public void Start();

    /// <summary>
    /// Stops measuring elapsed time
    /// </summary>
    /// <returns>The elapsed time</returns>
    public TimeSpan Stop();
}
