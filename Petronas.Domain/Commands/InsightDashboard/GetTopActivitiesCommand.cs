namespace Petronas.Domain.Commands
{
    public class GetTopActivitiesCommand : InsightDashboardBaseCommand
    {
        public int Top { get; set; } = 5;
    }
}
