using Petronas.Core.Common;
using Petronas.Core.Helpers;
using System;
using System.ServiceProcess;

namespace Petronas.EmailSenderService
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        static void Main(string[] args)
        {
            //configure Logger
            LoggerHelper.IsWriteLog = (string.Compare(CommonHelper.GetAppSetting(Constant.EmailConfiguration.IsWriteLog), "true", StringComparison.OrdinalIgnoreCase) == 0);
            LoggerHelper.LogPath = CommonHelper.GetAppSetting(Constant.EmailConfiguration.LogPath);
            LoggerHelper.Init();


            //run service
            var service = new EmailSenderService();
            if (Environment.UserInteractive)
            {
                service.RunAsConsole(args);
            }
            else
            {
                var servicesToRun = new ServiceBase[] { service };
                ServiceBase.Run(servicesToRun);
            }
        }
    }
}
