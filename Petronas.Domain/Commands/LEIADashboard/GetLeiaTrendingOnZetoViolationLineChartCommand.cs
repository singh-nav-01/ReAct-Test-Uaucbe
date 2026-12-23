namespace Petronas.Domain.Commands
{
    public class GetLeiaTrendingOnZetoViolationLineChartCommand : InsightDashboardSearchCommand
    {
        public string ZetoName { get; set; }
        public string ParentChecklistNames { get; set; }
    }
}
