namespace Petronas.Domain.Commands
{
    public class GetHazardRiskCalculationCommand : InsightDashboardBaseCommand
    {
        public string ParentChecklistName { get; set; }
    }
}
