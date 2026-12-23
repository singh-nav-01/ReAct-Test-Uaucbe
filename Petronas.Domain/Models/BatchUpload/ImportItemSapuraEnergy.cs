using System;
using System.Collections.Generic;

namespace Petronas.Domain.Models.BatchUpload
{

    public class ImportItemSapuraEnergy 
    {
        public List<ImportItemSapuraEnergyData> TemplateBatchImport { get; set; }

        public bool IsErrorSheetName { get; set; }
        public bool IsErrorColumn { get; set; }
        public bool IsValidUAUC { get; set; }
        public bool IsErrorFormat { get; set; }
        public bool IsBlankData { get; set; }
        public string FileName { get; set; }
        public int TotalRecord { get; set; }

    }

    [Serializable]
    public class ImportItemSapuraEnergyData : ImportItem
    {
        public  string Rig { get; set; }
        public  string RecordNo { get; set; }
        public  string WeekNo { get; set; }
        public  string ObservationDate { get; set; }
        public  string Age { get; set; }
        public  string PositiveorHazard { get; set; }
        public  string HazardType { get; set; }
        public  string HazardClass { get; set; }
        public  string Observer { get; set; }
        public  string GoodSpot { get; set; }
        public  string StopWorkAuthorityUsed { get; set; }
        public  string DescriptionofPositiveorHazardObservations { get; set; }
        public  string DescriptionofActionsTaken { get; set; }
        public  string HazardCategories { get; set; }
        public  string ActionParty { get; set; }
        public  string CompletionDate { get; set; }
        public  string CommentsFeedback { get; set; }
    }
}
