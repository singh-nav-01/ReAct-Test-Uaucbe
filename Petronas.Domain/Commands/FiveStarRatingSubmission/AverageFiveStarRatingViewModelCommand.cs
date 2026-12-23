using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands
{
    public class AverageFiveStarRatingViewModelCommand : ICommand
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public Guid? SurveyId { get; set; }
        public string ReferenceNumber { get; set; }
        public int? Rate { get; set; }
        public string TenantId { get; set; }
    }
}
