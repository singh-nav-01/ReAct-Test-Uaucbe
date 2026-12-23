using Hangfire;
using Petronas.Data;
using Petronas.Data.Infrastructure;
using System;
using System.Threading.Tasks;

namespace Petronas.WebApi.TimerJob
{
    public interface IPreprocessingCategorySyncJob
    {
        Task RunAsync();
    }

    public class PreprocessingCategorySyncJob : IPreprocessingCategorySyncJob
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
                    unitOfWork.DataContext.Database.ExecuteSqlCommand($"EXEC [dbo].[SP_SYNC_DATA_HAZARD_CATEGORY]");
                    unitOfWork.DataContext.Database.ExecuteSqlCommand($"EXEC [dbo].[SP_SYNC_DATA_POTENTIAL_INCIDENT_CATEGORY]");
                    unitOfWork.DataContext.Database.ExecuteSqlCommand($"EXEC [dbo].[SP_SYNC_DATA_ZETO_CATEGORY]");

                    unitOfWork.DataContext.Database.ExecuteSqlCommand($"EXEC [dbo].[SP_SYNC_DATA_HAZARD_CATEGORY_EXTENSION]");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ex = " + ex);
            }
        }
    }
}
