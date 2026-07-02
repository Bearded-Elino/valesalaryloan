using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Vale.Employer.Common;
using Volo.Abp;
using Volo.Abp.Authorization;
using Volo.Abp.Validation;

namespace Vale.SalaryLoan.Middlewares
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (UserFriendlyException ex)
            {
                _logger.LogWarning(ex, "User friendly exception: {Message}", ex.Message);
                context.Response.StatusCode = (int)HttpStatusCode.UnprocessableEntity;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(
                    SResponse<object>.Fail("422", ex.Message));
            }
            catch (AbpValidationException ex)
            {
                _logger.LogWarning(ex, "Validation exception");
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(
                    SResponse<object>.Fail("400", ex.Message));
            }
            catch (AbpAuthorizationException ex)
            {
                _logger.LogWarning(ex, "Authorization exception");
                context.Response.StatusCode = context.User.Identity?.IsAuthenticated == true
                    ? (int)HttpStatusCode.Forbidden
                    : (int)HttpStatusCode.Unauthorized;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(
                    SResponse<object>.Fail("AUTH_ERROR", ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception");
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(
                    SResponse<object>.Fail("500", "An unexpected error occurred. Please try again later."));
            }
            
        }
    }
}
