using System;

namespace Petronas.Domain.Commands
{
    public class GetZetoCategoryTablesCommand : InsightDashboardBaseCommand
    {
        public Guid? PotentialZetoId { get; set; }
        public int Limit { get; set; } = 4;
    }
}
