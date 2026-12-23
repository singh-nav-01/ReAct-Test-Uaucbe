using Hangfire;
using Petronas.Data;
using Petronas.Data.Infrastructure;
using System;
using System.Threading.Tasks;

namespace Petronas.WebApi.TimerJob
{
    public interface IZetoSyncJob
    {
        Task RunAsync();
    }

    public class ZetoSyncJob : IZetoSyncJob
    {
        [AutomaticRetry(Attempts = 0)]
        [DisableConcurrentExecution(timeoutInSeconds: 15 * 60)]
        public async Task RunAsync()
        {
            try
            {
                using (var unitOfWork = new PetronasUnitOfWork(null, new PetronasDbContext(), null))
                {
                    var startDate = DateTime.Today.AddMonths(-1);

                    unitOfWork.DataContext.Database.CommandTimeout = 360;
                    await unitOfWork.DataContext.Database.ExecuteSqlCommandAsync($"EXEC [dbo].[SP_SYNC_DATA_ZETO] NULL");
                    await unitOfWork.DataContext.Database.ExecuteSqlCommandAsync($"EXEC [dbo].[SP_SYNC_DATA_ZETO_POTENTIALINCIDENT] NULL");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ex = " + ex);
            }
        }
    }
}
