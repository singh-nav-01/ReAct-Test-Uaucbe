using Petronas.Core.Helpers.CustomAttributes;
using System;

namespace Petronas.Domain.Models
{
    public class ExportExcelActionItemMultipleModel : ExportExcelActionItemModel, IExportExcelTabSet
    {
        [ExcelHeader("Action Item Category", 1)]
        public string ActionItemCategory { get; set; }

        public string ReportStatus { get; set; }



        #region Using for filter

        public Guid? LocationId { get; set; }
        public Guid OpuId { get; set; }
        public Guid? BuId { get; set; }

        #endregion
    }
}
