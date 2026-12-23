using Hangfire;
using Petronas.Data;
using Petronas.Data.Infrastructure;
using System;
using System.Threading.Tasks;

namespace Petronas.WebApi.TimerJob
{
    public interface INearRepeatSyncJob
    {
        Task RunAsync();
    }

    public class NearRepeatSyncJob : INearRepeatSyncJob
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
                    await unitOfWork.DataContext.Database.ExecuteSqlCommandAsync($"EXEC [dbo].[SP_SYNC_DATA_NEARREPEAT] NULL");
                    await unitOfWork.DataContext.Database.ExecuteSqlCommandAsync($"EXEC [dbo].[SP_SYNC_DATA_NEARREPEAT_DETAILS] NULL");
                    await unitOfWork.DataContext.Database.ExecuteSqlCommandAsync($"EXEC [dbo].[SP_SYNC_DATA_NEARREPEAT_PARENTCHECKLIST_DETAILS] NULL");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ex = " + ex);
            }
        }
    }
}
