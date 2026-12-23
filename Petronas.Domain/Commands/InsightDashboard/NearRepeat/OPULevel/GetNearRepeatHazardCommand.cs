namespace Petronas.Domain.Commands
{
    public class GetNearRepeatHazardCommand : InsightDashboardBaseCommand
    {
        public string Observation { get; set; }
        public int PageSize { get; set; } = 3;
    }
}
