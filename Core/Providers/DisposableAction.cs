using System.Diagnostics.CodeAnalysis;

namespace Directorate.Health.Audit.Core.Providers;

/// <inheritdoc />
/// <summary>
/// Provides a disposable wrapper for a histogram counter that when disposed records
/// </summary>
[ExcludeFromCodeCoverage(Justification = "Simple wrapper")]
public sealed class DisposableAction : IDisposable
{
    private readonly Action disposeAction;

    /// <summary>
    /// Initializes a new instance of the <see cref="DisposableAction"/> class.
    /// </summary>
    /// <param name="disposeAction"></param>
    public DisposableAction(Action disposeAction)
    {
        this.disposeAction = disposeAction;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        disposeAction();
    }
}
