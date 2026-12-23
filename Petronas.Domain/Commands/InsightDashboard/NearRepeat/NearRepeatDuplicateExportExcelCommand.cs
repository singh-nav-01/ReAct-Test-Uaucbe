namespace Petronas.Domain.Commands
{
    public class NearRepeatDuplicateExportExcelCommand : BaseExportExcelCommand
    {
        public string Observation { get; set; }

        // Potential Incident
        public string ParentChecklistName { get; set; }
        public string PotentialIncidentCategory { get; set; }
    }
}
