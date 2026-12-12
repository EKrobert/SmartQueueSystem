using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace SmartQueue.API.Exceptions;

public class GlobalExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext ctx, Exception ex, CancellationToken ct)
    {
        if (ex is not AppException app) return false;

        ctx.Response.StatusCode = app.StatusCode;
        await ctx.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = app.StatusCode,
            Detail = app.Message
        }, ct);
        return true;
    }
}