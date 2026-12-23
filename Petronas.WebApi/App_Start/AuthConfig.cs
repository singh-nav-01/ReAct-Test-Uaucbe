using Microsoft.Owin;
using Microsoft.Owin.Security.OAuth;
using Owin;
using Petronas.WebApi.Filters;

namespace Petronas.WebApi
{
    /// <summary>
    /// Autofac configuration
    /// </summary>
    public static class AuthConfig
    {
        /// <summary>
        /// OAuthBearerAuthenticationOptions
        /// </summary>
        public static OAuthBearerAuthenticationOptions OAuthBearerOptions { get; private set; }

        /// <summary>
        /// Configuration IAppBuilder
        /// </summary>
        /// <param name="app"></param>
        public static void Configure(IAppBuilder app)
        {
            // Apply token request throttling before OAuth middleware
            //app.Use<TokenThrottleMiddleware>();
            //use a cookie to temporarily store information about a user logging in with a third party login provider
            app.UseExternalSignInCookie(Microsoft.AspNet.Identity.DefaultAuthenticationTypes.ExternalCookie);
            OAuthBearerOptions = new OAuthBearerAuthenticationOptions();

            var oAuthServerOptions = new OAuthAuthorizationServerOptions
            {
                AllowInsecureHttp = true,
                TokenEndpointPath = new PathString("/api/v1/token"),
                //AccessTokenExpireTimeSpan = TimeSpan.FromMinutes(2),
                Provider = new SimpleAuthorizationServerProvider(),
                RefreshTokenProvider = new SimpleRefreshTokenProvider()
            };

            // Token Generation
            app.UseOAuthAuthorizationServer(oAuthServerOptions);
            app.UseOAuthBearerAuthentication(OAuthBearerOptions);
        }
    }
}