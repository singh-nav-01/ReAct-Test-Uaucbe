namespace Petronas.Domain.Commands
{
    public class GetHazardTabCommand : InsightDashboardBaseCommand
    {
        public string ParentChecklistName { get; set; }
        public string HazardClassification { get; set; }
    }
}
