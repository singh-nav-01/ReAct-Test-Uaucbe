using Hangfire;
using Petronas.Data;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Handlers;
using Petronas.Domain.Services.Impl.Services;
using System;
using System.Threading.Tasks;

namespace Petronas.WebApi.TimerJob
{
    public interface IOracleSyncJob
    {
        Task RunAsync();
        Task ExecuteAsync();
    }

    public class OracleSyncJob : IOracleSyncJob
    {
        [AutomaticRetry(Attempts = 0)]
        [DisableConcurrentExecution(timeoutInSeconds: 15 * 60)]
        public async Task RunAsync()
        {
            try
            {
                using (var unitOfWork = new PetronasUnitOfWork(null, new PetronasDbContext(), null))
                {
                    var handler = new SyncOracleHandler(unitOfWork);
                    var countUpdated = await handler.ExecuteAsync(new SyncOracleCommand());
                    Console.WriteLine("[Orga] CountUpdated = " + countUpdated);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ex = " + ex);
            }
        }

        [AutomaticRetry(Attempts = 0)]
        [DisableConcurrentExecution(timeoutInSeconds: 15 * 60)]
        public async Task ExecuteAsync()
        {
            try
            {
                using (var unitOfWork = new PetronasUnitOfWork(null, new PetronasDbContext(), null))
                {
                    var service = new OrgaSynchronizationService(unitOfWork);

                    if (DateTime.Now.DayOfWeek == DayOfWeek.Sunday)
                    {
                        await service.SyncFromOrganization();
                    }
                    await service.UpdateUserInformation();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ex = " + ex);
            }
        }
    }
}