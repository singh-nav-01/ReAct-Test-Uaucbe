namespace Petronas.Domain.Commands
{
    public class GetNearRepeatParentChecklistCommand : InsightDashboardBaseCommand
    {
        public string PotentialIncidentCategory { get; set; }
        public string ParentChecklistName { get; set; }

        public int Top { get; set; } = 5;
    }
}
