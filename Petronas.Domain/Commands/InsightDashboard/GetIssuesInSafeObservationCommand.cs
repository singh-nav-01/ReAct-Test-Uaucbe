namespace Petronas.Domain.Commands
{
    public class GetIssuesInSafeObservationCommand : InsightDashboardBaseCommand
    {
        public int Top { get; set; } = int.MaxValue;
    }
}
