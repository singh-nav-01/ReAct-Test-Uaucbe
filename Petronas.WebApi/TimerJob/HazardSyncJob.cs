using Hangfire;
using Petronas.Data;
using Petronas.Data.Infrastructure;
using System;
using System.Threading.Tasks;

namespace Petronas.WebApi.TimerJob
{
    public interface IHazardSyncJob
    {
        Task RunAsync();
    }

    public class HazardSyncJob : IHazardSyncJob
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
                    await unitOfWork.DataContext.Database.ExecuteSqlCommandAsync($"EXEC [dbo].[SP_SYNC_DATA_HAZARD] NULL");
                    await unitOfWork.DataContext.Database.ExecuteSqlCommandAsync($"EXEC [dbo].[SP_SYNC_DATA_HAZARD_POTENTIALINCIDENT] NULL");
                    await unitOfWork.DataContext.Database.ExecuteSqlCommandAsync($"EXEC [dbo].[SP_SYNC_DATA_HAZARD_POTENTIALINCIDENT_SUBCATEGORY]");

                    await unitOfWork.DataContext.Database.ExecuteSqlCommandAsync($"EXEC [dbo].[SP_SYNC_DATA_HAZARD_EXTENSION] NULL");
                    await unitOfWork.DataContext.Database.ExecuteSqlCommandAsync($"EXEC [dbo].[SP_SYNC_DATA_HAZARD_POTENTIALINCIDENT_EXTENSION] NULL");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ex = " + ex);
            }
        }
    }
}
