namespace Petronas.Domain.Commands
{
    public class GetNearRepeatTabCommand : InsightDashboardBaseCommand
    {
        public string PotentialIncidentCategory { get; set; }
        public string ParentChecklistName { get; set; }
    }
}
