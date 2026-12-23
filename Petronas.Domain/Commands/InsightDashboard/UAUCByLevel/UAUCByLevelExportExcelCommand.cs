using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands
{
    public class UAUCByLevelExportExcelCommand : BaseExportExcelCommand
    {
        public UAUCByLevelExportExcelCommand()
        {
            ChildLocationLeafIds = new List<Guid>();
        }

        public int DateRange { get; set; }
        public int OverdueDateRange { get; set; }
        public Guid? ChildLocationId { get; set; }
        public List<Guid> ChildLocationLeafIds { get; set; } // From Request filter
        public string ReportCategory { get; set; }
        public string HazardClassification { get; set; }
    }
}
