namespace Petronas.Domain.Commands
{
    public class GetStopWorkDonutChartByClassificationCommand : InsightDashboardBaseCommand
    {
        public string HazardClassification { get; set; }
    }
}
