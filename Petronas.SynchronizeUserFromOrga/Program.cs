using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.SynchronizeUserFromOrga.Helper;
using System;
using System.Configuration;
using System.Threading.Tasks;

namespace Petronas.SynchronizeUserFromOrga
{
    static class Program
    {
        static void Main(string[] args)
        {
            LoggerHelper.IsWriteLog = (string.Compare(ConfigurationManager.AppSettings.Get(Constant.EmailConfiguration.IsWriteLog), "true", StringComparison.OrdinalIgnoreCase) == 0);
            LoggerHelper.LogPath = ConfigurationManager.AppSettings.Get(Constant.EmailConfiguration.LogPath);
            LoggerHelper.Init();
            MainAsync(args).Wait();
        }

        static async Task MainAsync(string[] args)
        {
            var synchronizeUserFromOrgaHelper = new SynchronizeUserFromOrgaHelper();
            await synchronizeUserFromOrgaHelper.SyncUserFromOrga();
        }
    }
}