namespace Petronas.Domain.Commands
{
    public class GetHazardChecklistTabCommand : InsightDashboardBaseCommand
    {
        public string ParentChecklistName { get; set; }
    }
}
