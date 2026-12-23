using Microsoft.Owin;
using Petronas.Core.Helpers;
using Petronas.Domain.Helpers;
using System;
using System.Threading.Tasks;

namespace Petronas.WebApi.Filters
{
    public class TokenThrottleMiddleware : OwinMiddleware
    {
        private readonly AzureBlobStorageThrottle _throttle;
        private const int MAX_REQUESTS = 5; // Max allowed requests per minute
        private static readonly TimeSpan EXPIRY_DURATION = TimeSpan.FromMinutes(1); // Reset every minute

        public TokenThrottleMiddleware(OwinMiddleware next) : base(next)
        {
            _throttle = new AzureBlobStorageThrottle("token-throttle-container", EXPIRY_DURATION);
        }

        public override async Task Invoke(IOwinContext context)
        {
            if (context.Request.Path.Value.Equals("/api/v1/token", StringComparison.OrdinalIgnoreCase))
            {
                string clientIp = GetClientIp(context);

                bool isThrottled = await _throttle.IsThrottledAsync(clientIp, MAX_REQUESTS);
                if (isThrottled)
                {
                    context.Response.StatusCode = 429;
                    context.Response.ReasonPhrase = "Too many requests. Please try again later.";
                    return;
                }
            }

            await Next.Invoke(context);
        }

        private string GetClientIp(IOwinContext context)
        {
            string forwardedFor = context.Request.Headers["X-Forwarded-For"];
            LoggerHelper.WriteLog($"X-Forwarded-For: {forwardedFor}");
            if (!string.IsNullOrEmpty(forwardedFor))
            {
                return forwardedFor.Split(',')[0].Trim(); // Get the first real IP
            }
            LoggerHelper.WriteLog($"Remote Ip Address: {context.Request.RemoteIpAddress}");
            return context.Request.RemoteIpAddress; // Fallback
        }
    }
}