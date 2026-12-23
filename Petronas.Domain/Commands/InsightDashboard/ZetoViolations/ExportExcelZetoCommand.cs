using System;

namespace Petronas.Domain.Commands
{
    public class ExportExcelZetoCommand : BaseExportExcelCommand
    {
        public Guid? PotentialZetoId { get; set; }

        public string PotentialIncidentCategory { get; set; }

        // Filter Issue Category
        public string IssueCategory { get; set; }
        public string IssueName { get; set; }
    }
}
