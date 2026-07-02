using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Vale.SalaryLoan.Middlewares
{
    public class RequestResponseLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestResponseLoggingMiddleware> _logger;

        private static readonly string[] SkippedPaths =
            ["/health", "/metrics", "/swagger", "/.well-known", "/connect"];

        public RequestResponseLoggingMiddleware(
            RequestDelegate next,
            ILogger<RequestResponseLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (ShouldSkip(context.Request.Path))
            {
                await _next(context);
                return;
            }

            // Log Request
            context.Request.EnableBuffering();
            var requestBody = await ReadBodyAsync(context.Request.Body);
            context.Request.Body.Position = 0;

            _logger.LogInformation(
                "Incoming {Method} {Path}{Query} | IP: {IP} | Body: {Body}",
                context.Request.Method,
                context.Request.Path,
                context.Request.QueryString,
                context.Connection.RemoteIpAddress?.ToString(),
                TruncateIfLong(requestBody));

            // Capture Response
            var originalResponseBody = context.Response.Body;
            using var responseBuffer = new MemoryStream();
            context.Response.Body = responseBuffer;

            await _next(context);

            responseBuffer.Position = 0;
            var responseBody = await new StreamReader(responseBuffer).ReadToEndAsync();
            responseBuffer.Position = 0;
            await responseBuffer.CopyToAsync(originalResponseBody);
            context.Response.Body = originalResponseBody;

            var level = context.Response.StatusCode >= 500
                ? LogLevel.Error
                : context.Response.StatusCode >= 400
                    ? LogLevel.Warning
                    : LogLevel.Information;

            _logger.Log(level,
                "Outgoing {StatusCode} for {Method} {Path} | Body: {Body}",
                context.Response.StatusCode,
                context.Request.Method,
                context.Request.Path,
                TruncateIfLong(responseBody));
        }

        private static bool ShouldSkip(PathString path) =>
            SkippedPaths.Any(s => path.StartsWithSegments(s));

        private static async Task<string> ReadBodyAsync(Stream body)
        {
            using var reader = new StreamReader(body, Encoding.UTF8, leaveOpen: true);
            return TruncateIfLong(await reader.ReadToEndAsync());
        }

        private static string TruncateIfLong(string s, int max = 4000) =>
            s.Length > max ? s[..max] + "...[truncated]" : s;
    }
}
