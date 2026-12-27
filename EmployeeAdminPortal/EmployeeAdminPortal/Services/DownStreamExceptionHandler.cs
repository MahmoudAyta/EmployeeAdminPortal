using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeAdminPortal.Services;

public class DownstreamExceptionHandler : IExceptionHandler
{
    private readonly ILogger<DownstreamExceptionHandler> _logger;

    public DownstreamExceptionHandler(ILogger<DownstreamExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        if (exception is not HttpRequestException ex) return false;

        _logger.LogError(ex, "Downstream service call failed");

        var status = ex.StatusCode is null
            ? StatusCodes.Status503ServiceUnavailable
            : StatusCodes.Status502BadGateway;

        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = status,
            Title = "Downstream service error",
            Detail = "PharmaPOS or Keycloak could not be reached or returned an error."
        }, ct);

        return true;
    }
}