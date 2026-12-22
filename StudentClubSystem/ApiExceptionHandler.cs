using Microsoft.AspNetCore.Diagnostics;
using StudentClubSystem.Application;
using StudentClubSystem.Domain;

namespace StudentClubSystem.Api;

public sealed class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception error, CancellationToken ct)
    {
        var (status, code, detail) = error switch
        {
            InvalidInput e => (400, e.Code, e.Message),
            NotFound e => (404, "not_found", e.Message),
            Conflict e => (409, e.Code, e.Message),
            BadHttpRequestException e => (e.StatusCode, "bad_request", "Sorğu düzgün deyil."),
            _ => (500, "server_error", "Sorğunu icra etmək mümkün olmadı.")
        };

        if (status == 500)
            logger.LogError(error, "Sorğu icra olunmadı. TraceId {TraceId}", context.TraceIdentifier);

        await Results.Problem(statusCode: status, detail: detail,
            extensions: new Dictionary<string, object?> { ["code"] = code, ["traceId"] = context.TraceIdentifier })
            .ExecuteAsync(context);
        return true;
    }
}
