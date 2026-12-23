using System;

namespace Petronas.Domain.Commands
{
    public class GetPotentialIncidentHazardCommand : InsightDashboardBaseCommand
    {
        public string Category { get; set; }
        public int Top { get; set; } = 5;
        public Guid? OrganizationId { get; set; }
        public string SubCategory { get; set; }
        public string PotentialIncidentSubCategory { get; set; }
        public string SubCategoryName { get; set; }
    }
}
