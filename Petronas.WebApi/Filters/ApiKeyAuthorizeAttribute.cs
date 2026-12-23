using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace Petronas.WebApi.Filters
{
    public class ApiKeyAuthorizeAttribute : AuthorizationFilterAttribute
    {
        private readonly string _appName;
        public ApiKeyAuthorizeAttribute(string appName)
        {
            _appName = appName;
        }
        public ApiKeyAuthorizeAttribute()
        {
        }
        private const string ApiKeyHeaderName = "x-api-key";

        public override async Task OnAuthorizationAsync(HttpActionContext actionContext,
            CancellationToken cancellationToken)
        {
            var identity = actionContext.RequestContext?.Principal?.Identity;
            if (identity != null && identity.IsAuthenticated)
            {
                return;
            }

            var apiKey = actionContext.Request.Headers.Where(t => t.Key.ToLower() == ApiKeyHeaderName)
                .Select(t => t.Value).FirstOrDefault()?.FirstOrDefault();
            // Ensure a key is configured; if not, treat as server misconfiguration and fail closed.
            var validApiKey = System.Configuration.ConfigurationManager.AppSettings["ApiKey"];
            if (_appName == "IGA")
            {
                validApiKey = System.Configuration.ConfigurationManager.AppSettings["ApiKeyIGA"];
            }
            if (string.IsNullOrEmpty(validApiKey))
            {
                actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.InternalServerError, "X-Api-Key not configured on server");
                return;
            }

            if (!await IsAuthorizedAsync(apiKey))
            {
                actionContext.Response =
                    actionContext.Request.CreateResponse(HttpStatusCode.Unauthorized, "Incorrect X-Api-Key");
            }
        }



        private async Task<bool> IsAuthorizedAsync(string apiKey)
        {
            // At this point we expect a configured key (checked in OnAuthorizationAsync)
            var validApiKey = System.Configuration.ConfigurationManager.AppSettings["ApiKey"];
            if (_appName == "IGA")
            {
                validApiKey = System.Configuration.ConfigurationManager.AppSettings["ApiKeyIGA"];
            }
            // Implement your logic to validate the API key here
            return await Task.FromResult(apiKey == validApiKey);
        }
    }
}