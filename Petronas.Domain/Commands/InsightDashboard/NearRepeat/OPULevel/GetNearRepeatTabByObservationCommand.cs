namespace Petronas.Domain.Commands
{
    public class GetNearRepeatTabByObservationCommand : InsightDashboardBaseCommand
    {
        public int Limit { get; set; } = 20;
    }
}
