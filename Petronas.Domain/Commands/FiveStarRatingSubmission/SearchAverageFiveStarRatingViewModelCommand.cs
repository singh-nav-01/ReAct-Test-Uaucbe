using System;

namespace Petronas.Domain.Commands
{
    public class SearchAverageFiveStarRatingViewModelCommand : SearchCommand
    {
        public string ReferenceNumber { get; set; }
        public Guid? SurveyId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? Rate { get; set; }
        public string TenantId { get; set; }
        public bool IsExport { get; set; }
    }
}
