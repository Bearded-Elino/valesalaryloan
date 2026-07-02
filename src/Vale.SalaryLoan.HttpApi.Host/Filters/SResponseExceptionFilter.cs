using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Threading.Tasks;
using Vale.Employer.Common;
using Volo.Abp;
using Volo.Abp.Authorization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Validation;

namespace Vale.SalaryLoan.Filters
{
    public class SResponseExceptionFilter : IAsyncExceptionFilter, ITransientDependency
    {
        private readonly ILogger<SResponseExceptionFilter> _logger;

        public SResponseExceptionFilter(ILogger<SResponseExceptionFilter> logger)
        {
            _logger = logger;
        }

        public Task OnExceptionAsync(ExceptionContext context)
        {
            var (statusCode, code, message) = context.Exception switch
            {
                UserFriendlyException ufe => (HttpStatusCode.UnprocessableEntity, "422", ufe.Message),
                AbpValidationException ave => (HttpStatusCode.BadRequest, "400", ave.Message),
                AbpAuthorizationException => (HttpStatusCode.Forbidden, "AUTH_ERROR", "You are not authorized to perform this action."),
                _ => (HttpStatusCode.InternalServerError, "500", "An unexpected error occurred. Please try again later.")
            };

            if (statusCode == HttpStatusCode.InternalServerError)
                _logger.LogError(context.Exception, "Unhandled exception");
            else
                _logger.LogWarning(context.Exception, "Handled exception: {Message}", context.Exception.Message);

            context.HttpContext.Response.StatusCode = (int)statusCode;
            context.Result = new ObjectResult(SResponse<object>.Fail(code, message));
            context.ExceptionHandled = true;

            return Task.CompletedTask;
        }
    }
}
