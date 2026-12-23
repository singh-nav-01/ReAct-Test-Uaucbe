using Petronas.Core.Common;
using Petronas.Core.Helpers;
using System;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Services
{
    public interface IClearCaptchaJob
    {
        Task RunAsync();
    }

    public class ClearCaptchaJob : IClearCaptchaJob
    {
        public async Task RunAsync()
        {
            try
            {
                var apiKey = System.Configuration.ConfigurationManager.AppSettings["UAUCApiKey"];
                var baseUrl = CommonHelper.GetAppSetting(Constant.Configuration.ApiUrl);
                baseUrl = baseUrl.Contains("api") ? baseUrl.TrimEnd('/') : baseUrl.TrimEnd('/') + "/api";
                var url = baseUrl + "/v1/captcha/clearCaptchaJob?apiKey=" + apiKey;
                var response = ApiHelper.Get(url);
            }
            catch (Exception ex)
            {
                LoggerHelper.WriteLog("Error run ClearCaptchaJob" + ex.Message);
            }
        }
    }
}