namespace Petronas.Domain.Commands
{
    public class GetLeiaHighlightRiskActivityLineChartCommand : InsightDashboardBaseCommand
    {
        public string ActivityName { get; set; }
        public string ParentChecklistNames { get; set; }
        public string ActivityPerformedBy { get; set; }
    }
}
