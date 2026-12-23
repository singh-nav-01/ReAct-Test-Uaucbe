using Microsoft.Owin;
using Microsoft.Owin.Cors;
using Owin;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.WebApi.Helper;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Runtime.Caching;
using System.Threading.Tasks;
using System.Web.Cors;
using System.Web.Http;

[assembly: OwinStartup(typeof(Petronas.WebApi.Startup))]
namespace Petronas.WebApi
{
    public partial class Startup
    {
        ///<Summary>
        /// 
        ///</Summary>
        public void Configuration(IAppBuilder app)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            string allowCorsUrl = CommonHelper.GetAppSetting(Constant.Configuration.CorsAllowedOrigins);
            if (!string.IsNullOrEmpty(allowCorsUrl))
            {
                var corsPolicy = new CorsPolicy()
                {
                    AllowAnyHeader = true,
                    AllowAnyMethod = true,
                    AllowAnyOrigin = false, // False by default, just left it here.
                    SupportsCredentials = true
                };

                IList<string> lstCorsUrl = allowCorsUrl.Split(',').Select(d => d.Trim()).ToList();
                foreach (var corsUrl in lstCorsUrl)
                {
                    corsPolicy.Origins.Add(corsUrl);
                }

                var corsOptions = new CorsOptions()
                {
                    PolicyProvider = new CorsPolicyProvider()
                    {
                        PolicyResolver = context => Task.FromResult(corsPolicy)
                    }
                };
                app.UseCors(corsOptions);
            }
            else
            {
                app.UseCors(CorsOptions.AllowAll);
            }

            var config = new HttpConfiguration();

            app.Use(async (ctx, next) =>
            {   //https://stackoverflow.com/a/41123756/193634
                try
                {
                    await next();
                }
                catch (OperationCanceledException)
                {
                    /*ignore this exception*/
                }
            });

            var container = ConfigureIoc(config, app);
            AuthConfig.Configure(app);
            ConfigureWebApi(config, app);


            //disable Swagger in Production
            var isDisableSwagger = CommonHelper.GetAppSettingBooleanValue(Constant.Configuration.DisableSwagger);
            if (!isDisableSwagger)
            {
                ConfigureSwagger(config, app);
            }


            AutoMapperConfig.Register();

            ServicePointManager
                    .ServerCertificateValidationCallback +=
                (sender, cert, chain, sslPolicyErrors) => true;

            LoggerHelper.IsWriteLog = (string.Compare(ConfigurationManager.AppSettings.Get(Constant.EmailConfiguration.IsWriteLog), "true", StringComparison.OrdinalIgnoreCase) == 0);
            LoggerHelper.LogPath = ConfigurationManager.AppSettings.Get(Constant.EmailConfiguration.LogPath);
            LoggerHelper.Init();
            var isDisableHangfire = CommonHelper.GetAppSettingBooleanValue(Constant.Configuration.DisableHangfire);
            if (!isDisableHangfire)
            {
                HangFireConfig.Register(app);
            }

            var cacheKeys = MemoryCache.Default.Select(kvp => kvp.Key).ToList();
            foreach (string cacheKey in cacheKeys)
            {
                MemoryCache.Default.Remove(cacheKey);
            }

            //RedisHelper.Initialize();
        }
    }
}
