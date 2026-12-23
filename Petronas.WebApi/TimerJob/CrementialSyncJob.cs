using Hangfire;
using Petronas.Data;
using Petronas.Data.Infrastructure;
using System;
using System.Threading.Tasks;

namespace Petronas.WebApi.TimerJob
{
    public interface ICrementialSyncJob
    {
        Task RunAsync();
    }

    public class CrementialSyncJob : ICrementialSyncJob
    {
        [AutomaticRetry(Attempts = 0)]
        [DisableConcurrentExecution(timeoutInSeconds: 15 * 60)]
        public async Task RunAsync()
        {
            try
            {
                using (var unitOfWork = new PetronasUnitOfWork(null, new PetronasDbContext(), null))
                {
                    var today = DateTime.Today;
                    var previousHour = DateTime.Now.AddHours(-1);

                    unitOfWork.DataContext.Database.CommandTimeout = 360;
                    await unitOfWork.DataContext.Database.ExecuteSqlCommandAsync($"EXEC [dbo].[SP_SYNC_DATA_HAZARD] '{previousHour}'"); // ObservationDate
                    await unitOfWork.DataContext.Database.ExecuteSqlCommandAsync($"EXEC [dbo].[SP_SYNC_DATA_HAZARD_POTENTIALINCIDENT] '{previousHour}'"); // ObservationDate
                    //await unitOfWork.DataContext.Database.ExecuteSqlCommandAsync($"EXEC [dbo].[SP_UPDATE_ACTIVITY_NAMES] '{today}'"); // UpdatedAt
                    //await unitOfWork.DataContext.Database.ExecuteSqlCommandAsync($"EXEC [dbo].[SP_UPDATE_PARENT_CHECKLIST_NAMES] '{today}'"); // UpdatedAt
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ex = " + ex);
            }
        }
    }
}