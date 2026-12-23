using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.EventGridPublishWebJob.Helper;
using System;
using System.Configuration;
using System.Threading.Tasks;

namespace Petronas.EventGridPublishWebJob
{
    class Program
    {
        static void Main(string[] args)
        {
            LoggerHelper.IsWriteLog = (string.Compare(ConfigurationManager.AppSettings.Get(Constant.EventGridPublishWebJobConstant.IsWriteLog), "true", StringComparison.OrdinalIgnoreCase) == 0);
            LoggerHelper.LogPath = ConfigurationManager.AppSettings.Get(Constant.EventGridPublishWebJobConstant.LogPath);
            LoggerHelper.Init();
            MainAsync(args).Wait();
        }

        static async Task MainAsync(string[] args)
        {
            var helper = new EventGridPublishHelper();
            await helper.SendWorkflowTask();
        }
    }
}
