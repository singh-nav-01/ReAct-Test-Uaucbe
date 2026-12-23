namespace Petronas.Domain.Commands
{
    public class GetNearRepeatDuplicateDonutChartCommand : InsightDashboardBaseCommand
    {
        public string PotentialIncidentCategory { get; set; }
        public string ParentChecklistName { get; set; }
    }
}
