using Petronas.Data.Infrastructure;
using Petronas.Data;
using System;
using System.Threading.Tasks;
using Petronas.Domain.Handlers.UAUCIntegration;
using Petronas.Domain.Commands.UAUCIntegration;
using Hangfire;

namespace Petronas.Domain.Handlers.Services
{
    public interface ISyncDataToUhseJob
    {
        Task RunAsync();
    }

    public class SyncDataToUhseJob : ISyncDataToUhseJob
    {
        [AutomaticRetry(Attempts = 0)]
        [DisableConcurrentExecution(timeoutInSeconds: 300)]
        public async Task RunAsync()
        {
            try
            {
                using (var unitOfWork = new PetronasUnitOfWork(null, new PetronasDbContext(), null))
                {
                    var handler = new SyncDataToHseHandler(unitOfWork);
                    await handler.ExecuteAsync(new SyncDataToUhseCommand());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ex = " + ex);
            }
        }
    }
}