using System;

namespace Petronas.Domain.Commands
{
    public class GetZetoLineChartCommand : InsightDashboardBaseCommand
    {
        public Guid? PotentialZetoId { get; set; }
    }
}
