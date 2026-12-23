namespace Petronas.Domain.Commands
{
    public class GetHazardByTypeCommand : InsightDashboardBaseCommand
    {
        public string HazardClassification { get; set; }
        public int? Top { get; set; }
    }
}
