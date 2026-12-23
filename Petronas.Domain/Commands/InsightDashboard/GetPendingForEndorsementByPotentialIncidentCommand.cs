namespace Petronas.Domain.Commands
{
    public class GetPendingForEndorsementByPotentialIncidentCommand : InsightDashboardBaseCommand
    {
        public int PendingForMoreThanDay { get; set; }
    }
}
