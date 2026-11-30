using System.Diagnostics;
using Directorate.Health.Audit.Core.Providers.Interfaces.Providers;

namespace Directorate.Health.Audit.Core.Providers.Providers;

/// <inheritdoc />
public class StopwatchProvider : IStopwatchProvider
{
    private Stopwatch? sw = null;

    /// <inheritdoc />
    public TimeSpan Elapsed => sw?.Elapsed ?? TimeSpan.Zero;

    /// <inheritdoc />
    public IStopwatchProvider StartNew()
    {
        var swp = new StopwatchProvider();
        swp.Start();
        return swp;
    }

    /// <inheritdoc />
    public void Start()
    {
        if (sw != null)
        {
            throw new InvalidOperationException("An already used stopwatch cannot be reused, use the StartNew() method to start a new stopwatch instance");
        }

        sw = new Stopwatch();
        sw.Start();
    }

    /// <inheritdoc />
    public TimeSpan Stop()
    {
        if (sw == null)
        {
            throw new InvalidOperationException("Cannot stop a stopwatch that has not yet been started, use the Start() method to start the stopwatch instance");
        }

        sw.Stop();
        return sw.Elapsed;
    }
}
