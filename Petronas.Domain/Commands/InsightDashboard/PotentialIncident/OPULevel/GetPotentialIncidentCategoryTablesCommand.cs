using System;

namespace Petronas.Domain.Commands
{
    public class GetPotentialIncidentCategoryTablesCommand : InsightDashboardBaseCommand
    {
        public string Category { get; set; }
        public int Limit { get; set; } = 4;
        public Guid? PotentialIncidentCategory { get; set; }
        public string PotentialIncidentSubCategory { get; set; }
        public string SlightLOPCCategory { get; set; }
        public string PotentialLOPCCategory { get; set; }
        public string SubCategory { get; set; }
        public string SubCategoryName { get; set; }
        public Guid? OrganizationId { get; set; }
    }
}
