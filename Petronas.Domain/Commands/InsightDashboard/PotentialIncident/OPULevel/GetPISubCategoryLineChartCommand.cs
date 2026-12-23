using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands
{
    public class GetPISubCategoryLineChartCommand : InsightDashboardBaseCommand
    {
        public Guid? ChildLocationId { get; set; }
        public List<Guid> ChildLocationLeafIds { get; set; } // From Request filter
        public string Category { get; set; }
        public string PotentialIncidentCategory { get; set; }
        public Guid? OrganizationId { get; set; } // BuId, OpuId, LocationId
    }
}
