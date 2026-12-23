using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands
{
    public class ExportExcelIssuesInSafeObservationMultipleTabCommand : BaseExportExcelMultipleTabCommand
    {
        public Guid ChildLocationId { get; set; }
        public List<Guid> ChildLocationLeafIds { get; set; } // From Request filter
        public string IssueName { get; set; }
    }
}
