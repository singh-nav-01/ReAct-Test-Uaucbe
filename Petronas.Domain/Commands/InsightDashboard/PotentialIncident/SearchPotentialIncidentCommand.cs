using System;

namespace Petronas.Domain.Commands
{
    public class SearchPotentialIncidentCommand : InsightDashboardSearchCommand
    {
        public string Category { get; set; }

        public Guid? ParentChecklistId { get; set; }

        // Filter Issue Category
        public string IssueCategory { get; set; }
        public string IssueName { get; set; }

        public Guid? OrganizationId { get; set; } // BuId, OpuId, LocationId

        public string SubCategory { get; set; }
        public string PotentialIncidentSubCategory { get; set; }
        public string SubCategoryName { get; set; }
    }
}
