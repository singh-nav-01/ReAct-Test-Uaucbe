using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands
{
    public class SearchPotentialIncidentByLevelCommand : InsightDashboardSearchCommand
    {
        public SearchPotentialIncidentByLevelCommand()
        {
            ChildLocationLeafIds = new List<Guid>();
        }

        public int DateRange { get; set; } = 30;
        public Guid? ChildLocationId { get; set; }
        public List<Guid> ChildLocationLeafIds { get; set; } // From Request filter
        public string PotentialIncidentCategory { get; set; }
        public string Category { get; set; }

        public string SubCategory { get; set; }
        public string PotentialIncidentSubCategory { get; set; }
        public string SubCategoryName { get; set; }
    }
}
