namespace Petronas.Domain.Commands
{
    public class GetHazardCategoryTablesCommand : InsightDashboardBaseCommand
    {
        public string ParentChecklistName { get; set; }
        public int Limit { get; set; } = 4;
    }
}
