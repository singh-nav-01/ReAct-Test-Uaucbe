using System;
using System.Collections.Generic;

namespace Petronas.Domain.Models.BatchUpload
{
    public class ImportItemVelesto
    {
        public List<ImportItemVelestoData> TemplateBatchImport { get; set; }

        public bool IsErrorSheetName { get; set; }
        public bool IsErrorColumn { get; set; }
        public bool IsValidUAUC { get; set; }
        public bool IsErrorFormat { get; set; }
        public bool IsBlankData { get; set; }
        public string FileName { get; set; }
        public int TotalRecord { get; set; }
    }

    [Serializable]
    public class ImportItemVelestoData : ImportItem
    {
        public string Seq { get; set; }
        public string HazardId { get; set; }
        public string HazardDate { get; set; }
        public string Description { get; set; }
        public string ImmediateAction { get; set; }
        public string Category { get; set; }
        public string SubCategory { get; set; }
        public string IsTOFs { get; set; }
        public string HaveSAILINR { get; set; }
        public string Condition { get; set; }
    }
}
