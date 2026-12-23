namespace Petronas.Domain.Commands
{
    public class GetTopActivitiesSubCategoryPieChartCommand : InsightDashboardBaseCommand
    {
        public string Activity { get; set; }
        public string PotentialIncidentCategory { get; set; }
    }
}
