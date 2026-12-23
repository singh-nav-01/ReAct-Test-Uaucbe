namespace Petronas.Domain.Commands
{
    public class GetHazardCommand : InsightDashboardBaseCommand
    {
        public int Top { get; set; } = 5;
    }
}
