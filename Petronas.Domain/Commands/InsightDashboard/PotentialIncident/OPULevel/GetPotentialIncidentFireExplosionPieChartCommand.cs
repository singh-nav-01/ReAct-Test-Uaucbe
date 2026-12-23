using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands
{
    public class GetPotentialIncidentFireExplosionPieChartCommand : InsightDashboardBaseCommand
    {
        public Guid? ChildLocationId { get; set; }
        public List<Guid> ChildLocationLeafIds { get; set; } // From Request filter
        public string Side { get; set; } // Left or Right
        public string Category { get; set; }
        public string SubCategory { get; set; }
        public string PotentialIncidentCategory { get; set; }

        public Guid? OrganizationId { get; set; } // BuId, OpuId, LocationId
    }
}
