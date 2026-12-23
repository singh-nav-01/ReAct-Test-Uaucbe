using Hangfire;
using Petronas.Data;
using Petronas.Data.Infrastructure;
using System;
using System.Threading.Tasks;

namespace Petronas.WebApi.TimerJob
{
    public interface IReportUpdateJob
    {
        Task RunAsync();
    }

    public class ReportUpdateJob : IReportUpdateJob
    {
        [AutomaticRetry(Attempts = 0)]
        [DisableConcurrentExecution(timeoutInSeconds: 15 * 60)]
        public async Task RunAsync()
        {
            try
            {
                using (var unitOfWork = new PetronasUnitOfWork(null, new PetronasDbContext(), null))
                {
                    unitOfWork.DataContext.Database.CommandTimeout = 360;
                    //await unitOfWork.DataContext.Database.ExecuteSqlCommandAsync($"EXEC [SP_UPDATE_PARENTCHECKLIST]");
                    //await unitOfWork.DataContext.Database.ExecuteSqlCommandAsync($"EXEC [dbo].[SP_UPDATE_ACTIVITY_NAMES]");
                    //await unitOfWork.DataContext.Database.ExecuteSqlCommandAsync($"EXEC [dbo].[SP_UPDATE_PARENT_CHECKLIST_NAMES]"); // Take long time for EXEC
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ex = " + ex);
            }
        }
    }
}
