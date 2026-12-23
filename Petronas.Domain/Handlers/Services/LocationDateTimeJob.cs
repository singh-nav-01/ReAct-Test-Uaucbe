using Petronas.Core.Common;
using Petronas.Core.Helpers;
using System;
using System.Threading.Tasks;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.Commands.MasterData.MDLocation;

namespace Petronas.Domain.Handlers.Services
{
    public interface ILocationDateTimeJob
    {
        Task RunAsync();
    }

    public class LocationDateTimeJob : ILocationDateTimeJob
    {
        private readonly IMDLocationService _mdLocationService;

        public LocationDateTimeJob(IMDLocationService mdLocationService)
        {
            _mdLocationService = mdLocationService;
        }

        public async Task RunAsync()
        {
            try
            {
                LoggerHelper.WriteLog("Start location date time job");
                await _mdLocationService.LocationDateTimeJobAsync(new LocationDateTimeJobCommand());
            }
            catch (Exception ex)
            {
                LoggerHelper.WriteLog("LocationDateTimeJob failed", ex);
            }
        }
    }
}