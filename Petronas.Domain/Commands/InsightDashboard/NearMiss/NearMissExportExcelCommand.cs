using System;

namespace Petronas.Domain.Commands
{
    public class NearMissExportExcelCommand : BaseExportExcelCommand
    {
        public Guid? NearMissCategory { get; set; }
    }
}
