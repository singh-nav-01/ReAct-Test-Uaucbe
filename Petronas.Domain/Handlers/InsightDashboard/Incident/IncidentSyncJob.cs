using Hangfire;
using Petronas.Data;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using System;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public interface IIncidentSyncJob
    {
        Task RunAsync();
    }

    public class IncidentSyncJob : IIncidentSyncJob
    {
        [AutomaticRetry(Attempts = 0)]
        [DisableConcurrentExecution(timeoutInSeconds: 15 * 60)]
        public async Task RunAsync()
        {
            using (var unitOfWork = new PetronasUnitOfWork(null, new PetronasDbContext(), null))
            {
                var syncUhseIncidentHandler = new SyncUhseIncidentHandler(unitOfWork);
                var countUhseIncidentUpdated = await syncUhseIncidentHandler.ExecuteAsync(new SyncUhseIncidentCommand());
                Console.WriteLine("countIncidentUpdated from UhseOnline = " + countUhseIncidentUpdated);

                var syncEdhIncidentHandler = new SyncEdhIncidentHandler(unitOfWork);
                var countEdhIncidentUpdated = await syncEdhIncidentHandler.ExecuteAsync(new SyncEdhIncidentCommand());
                Console.WriteLine("countIncidentUpdated from Edh = " + countEdhIncidentUpdated);
            }
        }
    }
}