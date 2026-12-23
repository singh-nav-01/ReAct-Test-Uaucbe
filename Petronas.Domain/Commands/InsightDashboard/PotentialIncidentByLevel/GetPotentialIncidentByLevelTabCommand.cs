namespace Petronas.Domain.Commands
{
    public class GetPotentialIncidentByLevelTabCommand : InsightDashboardBaseCommand
    {
        public int DateRange { get; set; } = 30;
        public string PotentialIncidentCategory { get; set; }
    }
}
