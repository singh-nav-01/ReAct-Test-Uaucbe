using System;

namespace Petronas.Domain.Commands
{
    public class SearchStopWorkCommand : InsightDashboardSearchCommand
    {
        public string HazardClassification { get; set; }
        public Guid? LevelId { get; set; }
        public Guid? SwaCategoryId { get; set; }
        public bool? PtwRelated { get; set; }
    }
}
