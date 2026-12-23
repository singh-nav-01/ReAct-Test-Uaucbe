namespace Petronas.Domain.Commands
{
    public class GetNearRepeatDonutChartCommand : InsightDashboardBaseCommand
    {
        public string PotentialIncidentCategory { get; set; }
        public string ParentChecklistName { get; set; }
    }
}
