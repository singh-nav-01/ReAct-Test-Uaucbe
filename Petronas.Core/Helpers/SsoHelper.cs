using Petronas.Core.Common;
using Petronas.Core.Model;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web;

namespace Petronas.Core.Helpers
{
    public class SsoHelper
    {
        public const string API_LIST_DOMAIN = "/api/Domains";
        public const string API_AUTHEN_LOGIN = "/api/Web/Auth/Login";
        //    /api/Domain/Sites
        //    /api/SignOn
        //    /api/Device/RegisterationToken
        //    /api/Decrypt
        //    /api/Logout
        //    /api/Auth/Login
        //    /api/Web/Login
        //    /api/Auth/AD
        //    /api/User/Profile

        public async Task<Guid> Login(string username, string password, string domain)
        {
            SsoResponse token = null;
            IPAddress iP = Dns.GetHostEntry(Dns.GetHostName()).AddressList[1];
            string hostName = HttpContext.Current.Server.MachineName;
            string userAgentText = HttpContext.Current.Request.Browser.Browser + " " + HttpContext.Current.Request.Browser.Version;
            var information = new LoginRequest()
            {
                Id = CommonHelper.GetAppSetting(Constant.Configuration.ApplicationId),
                ApplicationId = CommonHelper.GetAppSetting(Constant.Configuration.ApplicationId),
                Domain = domain,
                Client = new LoginClient()
                {
                    Ip = iP.ToString(),
                    HostName = hostName,
                    UserAgent = userAgentText,
                },
                UserId = username.Split('@')[0],
                Password = password
            };

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(CommonHelper.GetAppSetting(Constant.Configuration.SSOApiBaseUrl));
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(Constant.Global.MediaTypeJson));

                var result = client.PostAsJsonAsync(API_AUTHEN_LOGIN, information);
                token = await result.Result.Content.ReadAsAsync<SsoResponse>();
            }
            return token.AccessToken;
        }

        public async Task<List<DomainModel>> GetListDomain()
        {
            var lstDomain = new List<DomainModel>();
            try
            {
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri(CommonHelper.GetAppSetting(Constant.Configuration.SSOApiBaseUrl));
                    client.DefaultRequestHeaders.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(Constant.Global.MediaTypeJson));

                    var result = client.GetAsync(API_LIST_DOMAIN);
                    lstDomain = await result.Result.Content.ReadAsAsync<List<DomainModel>>();
                }
            }
            catch (System.Exception ex)
            {
                return lstDomain;
            }

            return lstDomain;
        }
    }
}
