using System;

namespace Petronas.Domain.Commands
{
    public class GetZetoTabCommand : InsightDashboardBaseCommand
    {
        public Guid? PotentialZetoId { get; set; }
    }
}
