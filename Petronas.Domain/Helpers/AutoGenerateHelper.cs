using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Data.Infrastructure;
using Petronas.Model.Entities;
using System;
using System.Configuration;
using System.Linq;
using System.Net.Http;

namespace Petronas.Domain.Helpers
{
    public static class AutoGenerateHelper
    {
        private static object Lock = new object();

        private const string RunningNumberQuery = @"IF EXISTS (SELECT 1 FROM dbo.UAUCRunningNumber WHERE MDEnterpriseId = '{0}' AND [ObservationYear] = '{1}')
        BEGIN
        UPDATE dbo.UAUCRunningNumber
        SET RunningNumber = RunningNumber + 1 
        OUTPUT Inserted.RunningNumber
        WHERE MDEnterpriseId = '{0}' AND ObservationYear = '{1}'
        END
        ELSE BEGIN
        INSERT INTO dbo.UAUCRunningNumber
        (
        Id,
        RunningNumber,
        ObservationYear,
        MDEnterpriseId,
        IsDeleted,
        InsertedById,
        InsertedAt,
        UpdatedById,
        UpdatedAt
        )
        SELECT
        NEWID(), 
        ISNULL(MAX(RunningNumber + 1), 1), 
        '{1}', 
        '{0}', 
        0, 
        '00000000-0000-0000-0000-000000000000',
        GETDATE(),
        '00000000-0000-0000-0000-000000000000', 
        GETDATE()
        FROM dbo.UAUCReport
        WHERE MDEnterpriseId = '{0}' AND YEAR(ObservationDateTime) = '{1}'
        END";

        public static void UpdateUaucNumber(IPetronasUnitOfWork unitOfWork, string opuName, UAUCReport report,
            Guid enterpriseId, Guid tenantId)
        {
            lock (Lock)
            {
                var uhseTenantId = unitOfWork.MDEnterpriseRepository.GetQuery(t => t.Id == enterpriseId)
                    .Select(t => t.UhseTenantId).FirstOrDefault();

                var sqlResults = unitOfWork
                    .SqlQuery<RunningNumberSqlResult>(string.Format(
                        RunningNumberQuery,
                        report.MDEnterpriseId,
                        report.ObservationDateTime.Value.Year
                      ));

                var runningNumber = 1;

                if (sqlResults.Any())
                {
                    runningNumber = sqlResults.FirstOrDefault().RunningNumber;
                }
                else
                {
                    var allUaucReport = unitOfWork.UAUCReportRepository
                        .GetQuery()
                        .Where(x => x.ObservationDateTime.Value.Year == report.ObservationDateTime.Value.Year &&
                                    enterpriseId == x.MDEnterpriseId);

                    runningNumber = !allUaucReport.Any() ? 1 : allUaucReport.Max(t => t.RunningNumber) + 1;
                }

                var referenceNo = string.Format(Constant.UAUC.ReferenceNoFormat.UAUCReportNo, opuName,
                    report.ObservationDateTime.Value.Year, runningNumber);

                report.RunningNumber = runningNumber;
                report.ReportNo = referenceNo;
                if (uhseTenantId != Guid.Empty)
                {
                    unitOfWork.UAUCReportRepository.Add(report);
                }
                else
                {
                    unitOfWork.UAUCReportRepository.AddWithoutLog(report);
                }
                unitOfWork.SaveChanges();
            }
        }

        public static string GetTitleByUaucNumber(string constant, string reportNo, int runningNumber)
        {
            return !string.IsNullOrWhiteSpace(reportNo) &&
                   reportNo != Constant.System.SystemGeneratedOnSave
                ? string.Format(constant, reportNo, runningNumber)
                : Constant.System.SystemGeneratedOnSave;
        }
    }

    public class RunningNumberSqlResult
    {
        public int RunningNumber { get; set; }
    }
}
