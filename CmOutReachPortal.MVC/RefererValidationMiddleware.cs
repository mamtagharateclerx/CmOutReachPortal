using ClosedXML;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.Extensions.Configuration;
using System;
using System.Linq;
using System.Security.Policy;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace CmOutReachPortal.MVC
{
    public class RefererValidationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly string[] _expectedOrigins;

        public RefererValidationMiddleware(RequestDelegate next, IConfiguration configuration)
        {
            _next = next;
            _expectedOrigins = configuration
                .GetSection("RefererValidation:ExpectedOrigins")
                .Get<string[]>();

            if (_expectedOrigins == null || _expectedOrigins.Length == 0)
            {
                throw new InvalidOperationException(
                    "RefererValidation:ExpectedOrigins must contain at least one origin.");
            }
        }

        public async Task Invoke(HttpContext context)
        {
            var method = context.Request.Method;

            // Validate Origin/Referer for state-changing requests
            if (method == HttpMethods.Post ||
                method == HttpMethods.Put ||
                method == HttpMethods.Delete ||
                method == HttpMethods.Patch)
            {
                var origin = context.Request.Headers["Origin"].ToString();
                var referer = context.Request.Headers["Referer"].ToString();

                bool isValid = false;

                // Validate Origin header
                if (!string.IsNullOrWhiteSpace(origin))
                {
                    isValid = _expectedOrigins.Any(expected =>
                        string.Equals(
                            origin.TrimEnd('/'),
                            expected.TrimEnd('/'),
                            StringComparison.OrdinalIgnoreCase));
                }

                // If Origin is not available, validate Referer header
                if (!isValid && !string.IsNullOrWhiteSpace(referer))
                {
                    isValid = _expectedOrigins.Any(expected =>
                        referer.StartsWith(
                            expected,
                            StringComparison.OrdinalIgnoreCase));
                }

                // Reject request if Origin and Referer are missing/invalid
                if (!isValid)
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    await context.Response.WriteAsync("Forbidden");
                    return;
                }
            }

            await _next(context);
        }
    }
}
