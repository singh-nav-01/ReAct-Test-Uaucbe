using Petronas.Domain.Models;
using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands
{
    public class SearchZetoCommand : InsightDashboardSearchCommand
    {
        public Guid? PotentialZetoId { get; set; }

        public string PotentialIncidentCategory { get; set; }

        // Filter Issue Category
        public string IssueCategory { get; set; }
        public string IssueName { get; set; }

        public List<ExportExcelMultySheetModel> Tabset { get; set; }
    }
}
