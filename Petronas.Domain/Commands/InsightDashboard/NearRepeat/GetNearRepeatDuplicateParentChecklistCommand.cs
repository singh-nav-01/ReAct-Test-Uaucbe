namespace Petronas.Domain.Commands
{
    public class GetNearRepeatDuplicateParentChecklistCommand : InsightDashboardBaseCommand
    {
        public string ParentChecklistName { get; set; }
        public string PotentialIncidentCategory { get; set; }

        public int Top { get; set; } = 5;
    }
}
