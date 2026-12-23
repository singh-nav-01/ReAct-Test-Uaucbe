using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands
{
    public class QualityCheckingExportExcelCommand : BaseExportExcelCommand
    {
        public QualityCheckingExportExcelCommand()
        {
            ChildLocationLeafIds = new List<Guid>();
        }

        public string QualityChekingType { get; set; }
        public Guid? ChildLocationId { get; set; }
        public List<Guid> ChildLocationLeafIds { get; set; } // From Request filter
    }
}
