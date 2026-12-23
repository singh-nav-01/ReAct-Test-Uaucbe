using System;

namespace Petronas.Domain.Commands.StatisticDashboard
{
    public class GetSubmisstionDetailByIndividualCommand : StatisticDashboardBaseCommand
    {
        public Guid? ReporterId { get; set; }
        public int PageNumber { get; set; } = 0;
        public int PageSize { get; set; } = 10;
        public string OrderBy { get; set; }
        public string OrderDirection { get; set; }
    }
}
