namespace Petronas.Domain.Commands
{
    public class GetLeiaPotentialIncidentLineChartCommand : InsightDashboardSearchCommand
    {
        public string PotentialIncidentName { get; set; }
        public string ParentChecklistNames { get; set; }
    }
}
