using Owin;
using Petronas.WebApi.Filters;
using Swashbuckle.Application;
using System;
using System.Configuration;
using System.IO;
using System.Net.Http;
using System.Reflection;
using System.Web.Http;

namespace Petronas.WebApi
{

    public partial class Startup
    {
        // For more information on configuring authentication, please visit https://go.microsoft.com/fwlink/?LinkId=301864
        ///<Summary>
        /// 
        ///</Summary>
        public void ConfigureSwagger(HttpConfiguration config, IAppBuilder app)
        {
            if (ConfigurationManager.AppSettings["DisableSwagger"] == "True")
            {
                return;
            }
            var thisAssembly = typeof(Startup).Assembly;

            //swagger documentation
            config
                .EnableSwagger(c =>
                {
                    c.SingleApiVersion("v1", "UAUC, UAUC Insight API");
                    c.IncludeXmlComments(GetXmlCommentsPathForControllers());
                    c.DescribeAllEnumsAsStrings(true);
                    c.DocumentFilter<AuthTokenOperation>();
                    c.BasicAuth("basic")
                        .Description("Basic HTTP Authentication");

                    c.RootUrl(req => req.RequestUri.GetLeftPart(UriPartial.Authority).TrimEnd('/') + '/' + req.GetRequestContext().VirtualPathRoot.TrimStart('/'));
                })
                .EnableSwaggerUi(c =>
                {
                    c.DocExpansion(DocExpansion.None);

                    //https://stevemichelotti.com/customize-authentication-header-in-swaggerui-using-swashbuckle/
                    c.InjectJavaScript(thisAssembly, "Petronas.WebApi.Content.swagger-basic-auth.js");
                });
        }

        private string GetXmlCommentsPathForControllers()
        {
            var baseDirectory = AppDomain.CurrentDomain.BaseDirectory + "bin\\";
            var commentsFileName = Assembly.GetExecutingAssembly().GetName().Name + ".XML";
            return Path.Combine(baseDirectory, commentsFileName);
        }
    }
}
