using Petronas.Domain.Models;
using System.Collections.Generic;

namespace Petronas.Domain.Commands
{
    public class BaseExportExcelMultipleTabCommand : BaseExportExcelCommand
    {
        public BaseExportExcelMultipleTabCommand()
        {
            Tabset = new List<ExportExcelMultySheetModel>();
        }

        public List<ExportExcelMultySheetModel> Tabset { get; set; }
    }
}
