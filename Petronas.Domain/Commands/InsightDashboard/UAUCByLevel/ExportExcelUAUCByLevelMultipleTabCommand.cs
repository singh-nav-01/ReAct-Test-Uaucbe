using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands
{
    public class ExportExcelUAUCByLevelMultipleTabCommand : BaseExportExcelMultipleTabCommand
    {
        public ExportExcelUAUCByLevelMultipleTabCommand()
        {
            ChildLocationLeafIds = new List<Guid>();
        }

        public Guid? ChildLocationId { get; set; }
        public List<Guid> ChildLocationLeafIds { get; set; } // From Request filter
        public string HazardClassification { get; set; }
    }
}
