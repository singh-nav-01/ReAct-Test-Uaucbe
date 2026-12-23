using System;

namespace Petronas.Domain.Commands
{
    public class SearchNearMissCommand : InsightDashboardSearchCommand
    {
        public Guid? NearMissCategory { get; set; }
    }
}
