using System;

namespace Petronas.Domain.Commands.MasterData
{
    public class SearchMDFiveStarRatingCommand : SearchCommand
    {
        public Guid? TenantId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
