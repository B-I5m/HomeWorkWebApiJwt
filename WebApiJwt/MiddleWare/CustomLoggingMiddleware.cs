using System.Diagnostics;
using System.Security.Claims;

namespace WebApiJwt.MiddleWare;

public class CustomLoggingMiddleware
{
    private readonly RequestDelegate _next;

    public CustomLoggingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            var method = context.Request.Method;
            var path = context.Request.Path;
            var userId = context.User.Identity?.IsAuthenticated == true
                ? context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                : "Anonymous";
            var clientIp = context.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
            var time = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

            Console.WriteLine(
                $"[{time}] {method} {path} | User: {userId} | IP: {clientIp}"
            );

            await _next(context);

            Console.WriteLine(
                $"Request completed with {context.Response.StatusCode} in {stopwatch.ElapsedMilliseconds} ms"
            );
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] {ex.Message}");
            throw;
        }
        finally
        {
            stopwatch.Stop();
        }
    }
}