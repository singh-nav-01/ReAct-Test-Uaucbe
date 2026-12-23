using System;

namespace Petronas.Domain.Commands.StatisticDashboard
{
    public class ExportExcelSubmissionDetailByIndividualCommand : StatisticDashboardBaseCommand
    {
        public Guid? ReporterId { get; set; }
    }
}
