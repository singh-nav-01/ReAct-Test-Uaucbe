using System;

namespace Petronas.Domain.Commands
{
    public class NearRepeatExportExcelCommand : BaseExportExcelCommand
    {
        public string Observation { get; set; }

        // Potential Incident
        public Guid? ParentChecklistId { get; set; }
        public string ParentChecklistName { get; set; }
        public string PotentialIncidentCategory { get; set; }
    }
}
