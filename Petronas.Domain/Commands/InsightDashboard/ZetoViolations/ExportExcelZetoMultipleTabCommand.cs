using System;

namespace Petronas.Domain.Commands
{
    public class ExportExcelZetoMultipleTabCommand : BaseExportExcelMultipleTabCommand
    {
        public int DateRange { get; set; } = 30;
        public Guid? ParentChecklistId { get; set; }
        public Guid? PotentialZetoId { get; set; }
        public string PotentialIncidentCategory { get; set; }

        // Filter Issue Category
        public string IssueCategory { get; set; }
        public string IssueName { get; set; }
    }
}
