namespace Petronas.Domain.Commands
{
    public class GetUAUCByLevelTabCommand : InsightDashboardBaseCommand
    {
        public int DateRange { get; set; } = 30;
        public int OverdueDateRange { get; set; } = 7;

        public string HazardClassification { get; set; }
    }
}
