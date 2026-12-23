namespace Petronas.Domain.Commands
{
    public class GetPotentialIncidentByLevelCommand : InsightDashboardBaseCommand
    {
        public int PageSize { get; set; } = 4;
    }
}
