using System;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace CmOutReachPortal.MVC
{
    public class ContentSecurityPolicyMiddleware
    {
        private readonly RequestDelegate _next;

        public ContentSecurityPolicyMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            var nonce = GenerateNonce();
            context.Items["Nonce"] = nonce;

            var formattedCsp = string.Format(
                "default-src 'self' https://elmcoreoutreachdemo.india.eclerx.com;" +
                "font-src 'self' data:;" +
                "style-src 'self' 'unsafe-inline';" +
                "script-src 'self' 'nonce-{0}' 'strict-dynamic' https://elmcoreoutreachdemo.india.eclerx.com;" +
                "img-src 'self' https://elmcoreoutreachdemo.india.eclerx.com data:;" +
                "object-src 'none';" +
                "base-uri 'self';" +
                "form-action 'self';" +
                "frame-ancestors 'none';",
                nonce);


            context.Response.Headers.Add("Content-Security-Policy", formattedCsp);
            context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
            context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");
            context.Response.Headers.Add("X-Frame-Options", "sameorigin");
            context.Response.Headers.Add("frame-ancestors", "sameorigin");
            context.Response.Headers.Add("Access-Control-Allow-Origin", "self");
            context.Response.Headers.Add("Access-Control-Allow-Headers", "Origin, X-Requested-With, Content-Type, Accept, Authorization, Token");
            context.Response.Headers.Add("Access-Control-Allow-Methods", "GET, POST, PUT, DELETE");
            context.Response.Headers.Add("Cache-Control", "no-store, no-cache");
            context.Response.Headers.Add("Pragma", "no-cache");
            context.Response.Headers.Add("referrer-policy", "strict-origin-when-cross-origin");
            //context.Response.Headers.Remove("Server");

            context.Response.OnStarting(state =>
            {
                var httpContext = (HttpContext)state;
                if (httpContext.Response.Headers.ContainsKey("Server"))
                {
                    httpContext.Response.Headers["Server"] = "";
                }
                if (httpContext.Response.Headers.ContainsKey("X-Powered-By"))
                {
                    httpContext.Response.Headers["X-Powered-By"] = "";
                }
                return Task.CompletedTask;
            }, context);
            await _next(context);
        }

        public string GenerateNonce(int length = 16)
        {
            byte[] bytes = new byte[length];
            using (var random = RandomNumberGenerator.Create())
            {
                random.GetBytes(bytes);
            }
            return Convert.ToBase64String(bytes)
                .Replace("-", "") // Remove hyphens from base64 string
                .Replace("=", ""); // Remove padding equals signs
        }
    }
}
