using System.Net;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Directorate.Health.Audit.Clients.AuditClient.ExceptionHandlers;

/// <inheritdoc />
/// <summary>
/// General exception handler that is ment to be used as the final catch for exceptions in the system
/// Any more specific exception handlers should be added before this one.
/// </summary>
public class GeneralExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GeneralExceptionHandler> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="GeneralExceptionHandler"/> class.
    /// </summary>
    /// <param name="logger"></param>
    public GeneralExceptionHandler(ILogger<GeneralExceptionHandler> logger)
    {
        this.logger = logger;
    }

    /// <inheritdoc />
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        logger.LogError("An error occurred while processing your request: {ErrorMessage}", exception.Message);
        var problemDetails = new ProblemDetails
                             {
                                 Status = (int)HttpStatusCode.InternalServerError,
                                 Type = exception.GetType().Name,
                                 Title = "An unhandled error occurred",
                                 Detail = exception.Message,
                             };
        await httpContext
              .Response
              .WriteAsJsonAsync(problemDetails, cancellationToken);

        // True signals that this exception was handled by this code and no further exception logic should be executed
        return true;
    }
}
