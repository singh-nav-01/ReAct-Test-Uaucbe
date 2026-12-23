using Hangfire;
using Petronas.Data;
using Petronas.Data.Infrastructure;
using System;
using System.Threading.Tasks;

namespace Petronas.WebApi.TimerJob
{
    public interface ICleanSyncJob
    {
        Task RunAsync();
    }

    public class CleanSyncJob : ICleanSyncJob
    {
        [AutomaticRetry(Attempts = 0)]
        [DisableConcurrentExecution(timeoutInSeconds: 15 * 60)]
        public async Task RunAsync()
        {
            //System.Diagnostics.Debugger.Launch();
            try
            {
                using (var unitOfWork = new PetronasUnitOfWork(null, new PetronasDbContext(), null))
                {
                    unitOfWork.DataContext.Database.CommandTimeout = 360;
                    await CleanRefreshToken(unitOfWork);
                    await CleanEmailSent(unitOfWork);
                    await CleanUaucAnlytic(unitOfWork);
                    await CleanUaucReport(unitOfWork);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ex = " + ex);
            }
        }

        private async Task CleanRefreshToken(PetronasUnitOfWork unitOfWork)
        {
            try
            {
                var cleanEmailSentCmd = @"DELETE RefreshToken
                    WHERE Id IN (
		            SELECT RT.Id
		            FROM (
			            SELECT [Subject]
				            ,MAX(InsertedAt) AS MaxInsertedAt
			            FROM RefreshToken
			            GROUP BY [Subject]
			            ) AS GRT
		            JOIN RefreshToken RT ON GRT.[Subject] = RT.[Subject]
		            WHERE RT.InsertedAt < GRT.MaxInsertedAt
		            )";
                await unitOfWork.DataContext.Database.ExecuteSqlCommandAsync(cleanEmailSentCmd);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ex = {ex}");
            }
        }

        private async Task CleanEmailSent(PetronasUnitOfWork unitOfWork)
        {
            try
            {
                var cleanEmailSentCmd = @"TRUNCATE TABLE [dbo].[EmailSent]";
                await unitOfWork.DataContext.Database.ExecuteSqlCommandAsync(cleanEmailSentCmd);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ex = {ex}");
            }
        }

        private async Task CleanUaucAnlytic(PetronasUnitOfWork unitOfWork)
        {
            try
            {
                var cleanCmd = @"
DELETE [dbo].[UAUCAnalytic]
WHERE Id IN (
		SELECT Id
		FROM [dbo].[UAUCReport]
		WHERE IsDeleted = 1
		);

DELETE [dbo].[UAUCAnalyticPreprocessing]
WHERE Id IN (
		SELECT Id
		FROM [dbo].[UAUCReport]
		WHERE IsDeleted = 1
		);

DELETE [dbo].[UAUCAnalyticSafe]
WHERE Id IN (
		SELECT Id
		FROM [dbo].[UAUCReport]
		WHERE IsDeleted = 1
		);

DELETE [dbo].[UAUCAnalyticSubcategory]
WHERE Id IN (
		SELECT Id
		FROM [dbo].[UAUCReport]
		WHERE IsDeleted = 1
		);

DELETE [dbo].[UAUCAnalyticNR]
WHERE Id IN (
		SELECT Id
		FROM [dbo].[UAUCReport]
		WHERE IsDeleted = 1
		);

DELETE [dbo].[UAUCAnalyticNRDate]
WHERE Id IN (
		SELECT Id
		FROM [dbo].[UAUCReport]
		WHERE IsDeleted = 1
		);

DELETE [dbo].[UAUCAnalyticRid]
WHERE ReportId IN (
		SELECT Id
		FROM [dbo].[UAUCReport]
		WHERE IsDeleted = 1
		);
";
                await unitOfWork.DataContext.Database.ExecuteSqlCommandAsync(cleanCmd);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ex = {ex}");
            }
        }

        private async Task CleanUaucReport(PetronasUnitOfWork unitOfWork)
        {
            try
            {
                var cleanCmd = @"
DELETE [dbo].[ActionItemRecommendedLocation]
WHERE ActionItemId IN (
		SELECT A.Id
		FROM dbo.ActionItem A
		JOIN dbo.UAUCReport R ON A.UAUCReportId = R.Id
		WHERE R.IsDeleted = 1
		);

DELETE [dbo].[ActionItemRecommendedLocation]
WHERE ActionItemId IN (
		SELECT Id
		FROM [dbo].[ActionItem]
		WHERE IsDeleted = 1
		);

DELETE [dbo].[ActionItem]
WHERE IsDeleted = 1;

DELETE [dbo].[ActionItem]
WHERE FindingId IN (
		SELECT Id
		FROM [dbo].[Finding]
		WHERE IsDeleted = 1
		);

DELETE [dbo].[ActionItem]
WHERE UAUCReportId IN (
		SELECT Id
		FROM [dbo].[UAUCReport]
		WHERE IsDeleted = 1
		);

DELETE [dbo].[Finding]
WHERE IsDeleted = 1;

DELETE [dbo].[Finding]
WHERE UAUCReportId IN (
		SELECT Id
		FROM [dbo].[UAUCReport]
		WHERE IsDeleted = 1
		);

DELETE [dbo].[UAUCReportChecklist]
WHERE IsDeleted = 1;

DELETE [dbo].[UAUCReportChecklist]
WHERE UAUCReportId IN (
		SELECT Id
		FROM [dbo].[UAUCReport]
		WHERE IsDeleted = 1
		);

DELETE [dbo].[UAUCReportActivities]
WHERE IsDeleted = 1;

DELETE [dbo].[UAUCReportActivities]
WHERE UAUCReportId IN (
		SELECT Id
		FROM [dbo].[UAUCReport]
		WHERE IsDeleted = 1
		);

DELETE [dbo].[UAUCReportElement]
WHERE IsDeleted = 1;

DELETE [dbo].[UAUCReportElement]
WHERE UAUCReportId IN (
		SELECT Id
		FROM [dbo].[UAUCReport]
		WHERE IsDeleted = 1
		);

DELETE [dbo].[UAUCReportOtherEndorser]
WHERE IsDeleted = 1;

DELETE [dbo].[UAUCReportOtherEndorser]
WHERE UAUCReportId IN (
		SELECT Id
		FROM [dbo].[UAUCReport]
		WHERE IsDeleted = 1
		);

DELETE [dbo].[UAUCReportOtherObserver]
WHERE IsDeleted = 1;

DELETE [dbo].[UAUCReportOtherObserver]
WHERE UAUCReportId IN (
		SELECT Id
		FROM [dbo].[UAUCReport]
		WHERE IsDeleted = 1
		);

DELETE [dbo].[UAUCReportOtherResumptionAuthority]
WHERE IsDeleted = 1;

DELETE [dbo].[UAUCReportOtherResumptionAuthority]
WHERE UAUCReportId IN (
		SELECT Id
		FROM [dbo].[UAUCReport]
		WHERE IsDeleted = 1
		);

DELETE [dbo].[UAUCReport]
WHERE IsDeleted = 1;
";
                await unitOfWork.DataContext.Database.ExecuteSqlCommandAsync(cleanCmd);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ex = {ex}");
            }
        }
    }
}
