using System;

namespace Petronas.Domain.Commands
{
    public class ExportExcelActionItemCommand : BaseExportExcelCommand
    {
        public Guid ReportId { get; set; }
    }
}
