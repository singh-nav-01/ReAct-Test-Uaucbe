
using ApiMultiPartFormData;
using Microsoft.Owin.Security.OAuth;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Owin;
using Petronas.WebApi.Filters;
using Swashbuckle.Application;
using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Web.Http;

namespace Petronas.WebApi
{
    public partial class Startup
    {
        private static void ConfigureWebApi(HttpConfiguration config, IAppBuilder app)
        {
            // Web API configuration and services
            // Configure Web API to use only bearer token authentication.
            config.SuppressDefaultHostAuthentication();
            config.Filters.Add(new HostAuthenticationFilter(OAuthDefaults.AuthenticationType));


            //Web API validations
            config.Filters.Add(new ValidateModelAttribute());
            config.Filters.Add(new CustomExceptionFitler());

            // Add multipart/form-data content type support.
            config.Formatters.Add(new MultipartFormDataFormatter());


            // Web API routes
            config.MapHttpAttributeRoutes(new WebApiCustomDirectRouteProvider("api"));

            // Redirect root to Swagger UI
            config.Routes.MapHttpRoute(
                name: "Swagger UI",
                routeTemplate: "",
                defaults: null,
                constraints: null,
                handler: new RedirectHandler(DefaultRootUrlResolver, "swagger/ui/index"));

            //Elmah catch all log
            //config.Services.Add(typeof(IExceptionLogger), new PetronasElmahExceptionLogger());
            //config.Services.Replace(typeof(IExceptionHandler), new CustomExceptionHandler());
            config.MessageHandlers.Add(new CustomNotFoundHandler());
            //config.Routes.IgnoreRoute("elmah", "{resource}.axd/{*pathInfo}");

            // Show detailed error message, this may not be desirable in Production
            config.IncludeErrorDetailPolicy = IncludeErrorDetailPolicy.Always;

            var jsonFormatter = config.Formatters.OfType<JsonMediaTypeFormatter>().First();
            jsonFormatter.SupportedMediaTypes.Add(new MediaTypeHeaderValue("application/octet-stream"));

            var jsonSerializerSettings = new JsonSerializerSettings();
            jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
            jsonSerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
            jsonFormatter.SerializerSettings = jsonSerializerSettings;

            //configure cache cow - disabled atm until further notice
            //app.UseActive

            app.UseWebApi(config);
        }
        ///<Summary>
        /// 
        ///</Summary>
        public static string DefaultRootUrlResolver(HttpRequestMessage req)
        {
            return req.RequestUri.GetLeftPart(UriPartial.Authority).TrimEnd('/') + '/' + req.GetRequestContext().VirtualPathRoot.TrimStart('/');
        }
    }

}
