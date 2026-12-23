namespace Petronas.Domain.Commands
{
    public class GetHazardSubCategoryTablesCommand : InsightDashboardBaseCommand
    {
        public string ParentChecklistName { get; set; }
        public string ChecklistName { get; set; }
        public int Limit { get; set; } = 4;
    }
}
