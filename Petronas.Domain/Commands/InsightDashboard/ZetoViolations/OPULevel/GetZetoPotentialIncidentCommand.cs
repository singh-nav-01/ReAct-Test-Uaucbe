using System;

namespace Petronas.Domain.Commands
{
    public class GetZetoPotentialIncidentCommand : InsightDashboardBaseCommand
    {
        public Guid? PotentialZetoId { get; set; }
    }
}
