namespace Petronas.Domain.Commands
{
    public class GetStopWorkDonutChartByLevelCommand : InsightDashboardBaseCommand
    {
        public string HazardClassification { get; set; }
    }
}
